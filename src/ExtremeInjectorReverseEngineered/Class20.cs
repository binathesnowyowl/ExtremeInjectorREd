using System;
using System.Collections.Specialized;
using System.Net;
using System.Runtime.CompilerServices;

internal sealed class Class20 : WebClient
{
	[CompilerGenerated]
	private CookieContainer cookieContainer_0;

	public Class20()
	{
		method_1(smethod_0());
	}

	[SpecialName]
	[CompilerGenerated]
	public CookieContainer method_0()
	{
		return cookieContainer_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1(CookieContainer cookieContainer_1)
	{
		cookieContainer_0 = cookieContainer_1;
	}

	WebRequest GetWebRequest(Uri address)
	{
		WebRequest webRequest = base.GetWebRequest(address);
		if (webRequest is HttpWebRequest httpWebRequest)
		{
			smethod_1(httpWebRequest, Class178.smethod_0(128));
			smethod_2(httpWebRequest, Class178.smethod_0(225));
			smethod_4((NameValueCollection)smethod_3((WebRequest)httpWebRequest), Class178.smethod_0(310), Class178.smethod_0(331));
			smethod_4((NameValueCollection)smethod_3((WebRequest)httpWebRequest), Class178.smethod_0(352), Class178.smethod_0(373));
			smethod_5(httpWebRequest, method_0());
			smethod_7(smethod_6(httpWebRequest), bool_0: false);
			smethod_8(httpWebRequest, bool_0: true);
			smethod_9(httpWebRequest, DecompressionMethods.GZip | DecompressionMethods.Deflate);
		}
		return webRequest;
	}

	WebResponse GetWebResponse(WebRequest request, IAsyncResult result)
	{
		WebResponse webResponse = base.GetWebResponse(request, result);
		Class171.smethod_334(this, webResponse);
		return webResponse;
	}

	WebResponse GetWebResponse(WebRequest request)
	{
		WebResponse webResponse = base.GetWebResponse(request);
		Class171.smethod_334(this, webResponse);
		return webResponse;
	}

	static CookieContainer smethod_0()
	{
		return new CookieContainer();
	}

	static void smethod_1(HttpWebRequest httpWebRequest_0, string string_0)
	{
		httpWebRequest_0.UserAgent = string_0;
	}

	static void smethod_2(HttpWebRequest httpWebRequest_0, string string_0)
	{
		httpWebRequest_0.Accept = string_0;
	}

	static WebHeaderCollection smethod_3(WebRequest webRequest_0)
	{
		return webRequest_0.Headers;
	}

	static void smethod_4(NameValueCollection nameValueCollection_0, string string_0, string string_1)
	{
		nameValueCollection_0.Add(string_0, string_1);
	}

	static void smethod_5(HttpWebRequest httpWebRequest_0, CookieContainer cookieContainer_1)
	{
		httpWebRequest_0.CookieContainer = cookieContainer_1;
	}

	static ServicePoint smethod_6(HttpWebRequest httpWebRequest_0)
	{
		return httpWebRequest_0.ServicePoint;
	}

	static void smethod_7(ServicePoint servicePoint_0, bool bool_0)
	{
		servicePoint_0.Expect100Continue = bool_0;
	}

	static void smethod_8(HttpWebRequest httpWebRequest_0, bool bool_0)
	{
		httpWebRequest_0.AllowAutoRedirect = bool_0;
	}

	static void smethod_9(HttpWebRequest httpWebRequest_0, DecompressionMethods decompressionMethods_0)
	{
		httpWebRequest_0.AutomaticDecompression = decompressionMethods_0;
	}
}
