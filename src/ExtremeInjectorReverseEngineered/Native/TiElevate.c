#include <windows.h>
#include <tlhelp32.h>
#include <sddl.h>

typedef LONG NTSTATUS;
typedef NTSTATUS (WINAPI *PFN_NtImpersonateThread)(HANDLE ThreadHandle, HANDLE TargetThreadHandle, PSECURITY_QUALITY_OF_SERVICE SecurityQos);

static DWORD  g_LastError = ERROR_SUCCESS;
static DWORD  g_FailStep  = 0;

static BOOL EnablePrivilege(LPCWSTR privilege) {
    HANDLE hToken;
    LUID luid;
    TOKEN_PRIVILEGES tp;
    if (!OpenProcessToken(GetCurrentProcess(), TOKEN_ADJUST_PRIVILEGES | TOKEN_QUERY, &hToken)) {
        g_LastError = GetLastError();
        return FALSE;
    }
    if (!LookupPrivilegeValueW(NULL, privilege, &luid)) {
        g_LastError = GetLastError();
        CloseHandle(hToken);
        return FALSE;
    }
    tp.PrivilegeCount = 1;
    tp.Privileges[0].Luid = luid;
    tp.Privileges[0].Attributes = SE_PRIVILEGE_ENABLED;
    AdjustTokenPrivileges(hToken, FALSE, &tp, sizeof(tp), NULL, NULL);
    g_LastError = GetLastError();
    CloseHandle(hToken);
    return g_LastError == ERROR_SUCCESS;
}

static void LightPrivilegeInToken(HANDLE hToken, LPCWSTR privilege) {
    LUID luid;
    TOKEN_PRIVILEGES tp;
    if (!LookupPrivilegeValueW(NULL, privilege, &luid)) return;
    tp.PrivilegeCount = 1;
    tp.Privileges[0].Luid = luid;
    tp.Privileges[0].Attributes = SE_PRIVILEGE_ENABLED;
    AdjustTokenPrivileges(hToken, FALSE, &tp, sizeof(tp), NULL, NULL);
}

static DWORD ObtainProcessPid(LPCWSTR exeName) {
    HANDLE hSnap = CreateToolhelp32Snapshot(TH32CS_SNAPPROCESS, 0);
    if (hSnap == INVALID_HANDLE_VALUE) return 0;
    PROCESSENTRY32W pe; pe.dwSize = sizeof(pe);
    DWORD pid = 0;
    if (Process32FirstW(hSnap, &pe)) {
        do {
            if (_wcsicmp(pe.szExeFile, exeName) == 0) { pid = pe.th32ProcessID; break; }
        } while (Process32NextW(hSnap, &pe));
    }
    CloseHandle(hSnap);
    return pid;
}

static DWORD ObtainTrustedInstallerPid(void) {
    SC_HANDLE hSCM = OpenSCManagerW(NULL, NULL, SC_MANAGER_CONNECT | SC_MANAGER_ENUMERATE_SERVICE);
    if (!hSCM) { g_LastError = GetLastError(); return 0; }
    SC_HANDLE hService = OpenServiceW(hSCM, L"TrustedInstaller", SERVICE_QUERY_STATUS | SERVICE_START);
    if (!hService) {
        g_LastError = GetLastError();
        CloseServiceHandle(hSCM);
        return 0;
    }
    if (!StartServiceW(hService, 0, NULL) && GetLastError() != ERROR_SERVICE_ALREADY_RUNNING) {
        g_LastError = GetLastError();
        CloseServiceHandle(hService);
        CloseServiceHandle(hSCM);
        return 0;
    }
    SERVICE_STATUS_PROCESS ssp;
    DWORD bytesNeeded;
    DWORD pid = 0;
    for (int i = 0; i < 100; i++) {
        if (QueryServiceStatusEx(hService, SC_STATUS_PROCESS_INFO, (LPBYTE)&ssp, sizeof(ssp), &bytesNeeded)) {
            if (ssp.dwCurrentState == SERVICE_RUNNING && ssp.dwProcessId != 0) { pid = ssp.dwProcessId; break; }
        }
        Sleep(100);
    }
    CloseServiceHandle(hService);
    CloseServiceHandle(hSCM);
    if (pid == 0) g_LastError = ERROR_SERVICE_NOT_ACTIVE;
    return pid;
}

static DWORD ObtainFirstThreadId(DWORD pid) {
    HANDLE hSnap = CreateToolhelp32Snapshot(TH32CS_SNAPTHREAD, 0);
    if (hSnap == INVALID_HANDLE_VALUE) return 0;
    THREADENTRY32 te; te.dwSize = sizeof(te);
    DWORD tid = 0;
    if (Thread32First(hSnap, &te)) {
        do {
            if (te.th32OwnerProcessID == pid) { tid = te.th32ThreadID; break; }
        } while (Thread32Next(hSnap, &te));
    }
    CloseHandle(hSnap);
    return tid;
}

static DWORD ObtainShellPid(void) {
    DWORD targetSession = WTSGetActiveConsoleSessionId();
    HWND hShell = GetShellWindow();
    if (hShell) {
        DWORD pid = 0, sess = 0;
        GetWindowThreadProcessId(hShell, &pid);
        ProcessIdToSessionId(pid, &sess);
        if (sess == targetSession) return pid;
    }
    HANDLE hSnap = CreateToolhelp32Snapshot(TH32CS_SNAPPROCESS, 0);
    if (hSnap == INVALID_HANDLE_VALUE) return 0;
    PROCESSENTRY32W pe; pe.dwSize = sizeof(pe);
    DWORD pid = 0;
    if (Process32FirstW(hSnap, &pe)) {
        do {
            if (_wcsicmp(pe.szExeFile, L"explorer.exe") == 0) {
                DWORD sess = 0;
                ProcessIdToSessionId(pe.th32ProcessID, &sess);
                if (sess == targetSession) { pid = pe.th32ProcessID; break; }
            }
        } while (Process32NextW(hSnap, &pe));
    }
    CloseHandle(hSnap);
    return pid;
}

static BOOL CurrentUserMatchesSid(LPCWSTR sidString) {
    HANDLE hToken;
    if (!OpenProcessToken(GetCurrentProcess(), TOKEN_QUERY, &hToken)) {
        g_LastError = GetLastError();
        return FALSE;
    }
    DWORD dwSize = 0;
    GetTokenInformation(hToken, TokenUser, NULL, 0, &dwSize);
    PTOKEN_USER pTokenUser = (PTOKEN_USER)GlobalAlloc(GMEM_FIXED, dwSize);
    if (!pTokenUser) {
        g_LastError = GetLastError();
        CloseHandle(hToken);
        return FALSE;
    }
    BOOL result = FALSE;
    if (GetTokenInformation(hToken, TokenUser, pTokenUser, dwSize, &dwSize)) {
        PSID targetSid = NULL;
        if (ConvertStringSidToSidW(sidString, &targetSid)) {
            result = EqualSid(pTokenUser->User.Sid, targetSid);
            LocalFree(targetSid);
        }
    }
    GlobalFree(pTokenUser);
    CloseHandle(hToken);
    g_LastError = ERROR_SUCCESS;
    return result;
}

static BOOL LaunchWithToken(HANDLE hPrimaryToken, LPCWSTR exePath) {
    STARTUPINFOW si = { sizeof(si) };
    si.lpDesktop = (LPWSTR)L"winsta0\\default";
    PROCESS_INFORMATION pi = { 0 };
    WCHAR cmd[MAX_PATH + 8];
    wsprintfW(cmd, L"\"%s\"", exePath);

    BOOL ok = CreateProcessWithTokenW(hPrimaryToken, 0, NULL, cmd,
        CREATE_UNICODE_ENVIRONMENT | CREATE_NEW_CONSOLE, NULL, NULL, &si, &pi);
    if (!ok) {
        g_LastError = GetLastError();
        ok = CreateProcessAsUserW(hPrimaryToken, cmd, NULL, NULL, NULL, FALSE,
            NORMAL_PRIORITY_CLASS | CREATE_UNICODE_ENVIRONMENT, NULL, NULL, &si, &pi);
    }
    if (!ok) { g_LastError = GetLastError(); return FALSE; }
    CloseHandle(pi.hProcess);
    CloseHandle(pi.hThread);
    return TRUE;
}

__declspec(dllexport) BOOL IsRunningAsTrustedInstaller(void) {
    return CurrentUserMatchesSid(L"S-1-5-80-956008885-3418522649-1831038044-1853292631-2271478464");
}

__declspec(dllexport) BOOL IsRunningAsSystem(void) {
    return CurrentUserMatchesSid(L"S-1-5-18");
}

__declspec(dllexport) BOOL IsElevatedIdentity(void) {
    return IsRunningAsTrustedInstaller() || IsRunningAsSystem();
}

__declspec(dllexport) BOOL ElevateToTrustedInstaller(void) {
    g_LastError = ERROR_SUCCESS;
    g_FailStep = 0;
    if (IsRunningAsTrustedInstaller()) return TRUE;

    if (!EnablePrivilege(SE_DEBUG_NAME))       { g_FailStep = 1; return FALSE; }
    EnablePrivilege(SE_IMPERSONATE_NAME);

    DWORD wlPid = ObtainProcessPid(L"winlogon.exe");
    if (wlPid == 0)                            { g_FailStep = 2; return FALSE; }

    HANDLE hWlProc = OpenProcess(PROCESS_QUERY_LIMITED_INFORMATION, FALSE, wlPid);
    if (!hWlProc) { g_LastError = GetLastError(); g_FailStep = 3; return FALSE; }

    HANDLE hSysToken = NULL;
    if (!OpenProcessToken(hWlProc, MAXIMUM_ALLOWED, &hSysToken)) {
        g_LastError = GetLastError(); g_FailStep = 4;
        CloseHandle(hWlProc);
        return FALSE;
    }
    CloseHandle(hWlProc);

    if (!ImpersonateLoggedOnUser(hSysToken)) {
        g_LastError = GetLastError(); g_FailStep = 4;
        CloseHandle(hSysToken);
        return FALSE;
    }
    CloseHandle(hSysToken);

    DWORD tiPid = ObtainTrustedInstallerPid();
    if (tiPid == 0) { g_FailStep = 5; RevertToSelf(); return FALSE; }

    DWORD tiTid = ObtainFirstThreadId(tiPid);
    if (tiTid == 0) { g_FailStep = 6; RevertToSelf(); return FALSE; }

    HANDLE hTiThread = OpenThread(THREAD_DIRECT_IMPERSONATION, FALSE, tiTid);
    if (!hTiThread) { g_LastError = GetLastError(); g_FailStep = 7; RevertToSelf(); return FALSE; }

    HMODULE hNtdll = GetModuleHandleW(L"ntdll.dll");
    PFN_NtImpersonateThread pNtImpersonateThread =
        (PFN_NtImpersonateThread)GetProcAddress(hNtdll, "NtImpersonateThread");
    if (!pNtImpersonateThread) {
        g_LastError = ERROR_PROC_NOT_FOUND; g_FailStep = 8;
        CloseHandle(hTiThread);
        RevertToSelf();
        return FALSE;
    }

    SECURITY_QUALITY_OF_SERVICE sqos;
    sqos.Length = sizeof(sqos);
    sqos.ImpersonationLevel = SecurityImpersonation;
    sqos.ContextTrackingMode = SECURITY_STATIC_TRACKING;
    sqos.EffectiveOnly = FALSE;

    NTSTATUS nt = pNtImpersonateThread(GetCurrentThread(), hTiThread, &sqos);
    CloseHandle(hTiThread);
    if (nt != 0) { g_LastError = ERROR_ACCESS_DENIED; g_FailStep = 8; RevertToSelf(); return FALSE; }

    HANDLE hTiToken = NULL;
    if (!OpenThreadToken(GetCurrentThread(), MAXIMUM_ALLOWED, TRUE, &hTiToken)) {
        g_LastError = GetLastError(); g_FailStep = 9;
        RevertToSelf();
        return FALSE;
    }

    HANDLE hPrimary = NULL;
    BOOL ok = DuplicateTokenEx(hTiToken, MAXIMUM_ALLOWED, NULL,
                               SecurityImpersonation, TokenPrimary, &hPrimary);
    CloseHandle(hTiToken);
    RevertToSelf();
    if (!ok) { g_LastError = GetLastError(); g_FailStep = 10; return FALSE; }

    LightPrivilegeInToken(hPrimary, SE_DEBUG_NAME);
    LightPrivilegeInToken(hPrimary, SE_IMPERSONATE_NAME);

    WCHAR exePath[MAX_PATH];
    GetModuleFileNameW(NULL, exePath, MAX_PATH);
    ok = LaunchWithToken(hPrimary, exePath);
    CloseHandle(hPrimary);
    if (!ok) g_FailStep = 11;
    return ok;
}

__declspec(dllexport) BOOL DegradeToInteractiveUser(void) {
    g_LastError = ERROR_SUCCESS;
    g_FailStep = 0;
    if (!IsElevatedIdentity()) return TRUE;

    DWORD explorerPid = ObtainShellPid();
    if (explorerPid == 0)                      { g_LastError = ERROR_NOT_FOUND; g_FailStep = 12; return FALSE; }

    HANDLE hProcess = OpenProcess(PROCESS_QUERY_LIMITED_INFORMATION, FALSE, explorerPid);
    if (!hProcess) { g_LastError = GetLastError(); g_FailStep = 13; return FALSE; }

    HANDLE hSource = NULL;
    BOOL ok = OpenProcessToken(hProcess, MAXIMUM_ALLOWED, &hSource);
    CloseHandle(hProcess);
    if (!ok) { g_LastError = GetLastError(); g_FailStep = 14; return FALSE; }

    HANDLE hPrimary = NULL;
    ok = DuplicateTokenEx(hSource, MAXIMUM_ALLOWED, NULL,
                          SecurityImpersonation, TokenPrimary, &hPrimary);
    CloseHandle(hSource);
    if (!ok) { g_LastError = GetLastError(); g_FailStep = 15; return FALSE; }

    WCHAR exePath[MAX_PATH];
    GetModuleFileNameW(NULL, exePath, MAX_PATH);
    ok = LaunchWithToken(hPrimary, exePath);
    CloseHandle(hPrimary);
    if (!ok) g_FailStep = 16;
    return ok;
}

__declspec(dllexport) DWORD TiGetLastError(void) { return g_LastError; }
__declspec(dllexport) DWORD TiGetFailStep(void)  { return g_FailStep; }
