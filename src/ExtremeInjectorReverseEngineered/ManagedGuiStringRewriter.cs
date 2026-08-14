using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

internal static class ManagedGuiStringRewriter
{
#if MODDED
	internal static int Rewrite(byte[] image, IEnumerable<string> visibleStrings)
	{
		if (image == null) throw new ArgumentNullException("image");
		Dictionary<string, string> replacements = new Dictionary<string, string>(StringComparer.Ordinal);
		foreach (string value in visibleStrings)
		{
			if (string.IsNullOrEmpty(value)) continue;
			string replacement = ModdedAppearance.Transform(value);
			if (!string.Equals(value, replacement, StringComparison.Ordinal)) replacements[value] = replacement;
		}
		if (replacements.Count == 0) throw new InvalidOperationException("No transformable GUI strings were supplied.");

		int peOffset = ReadInt32(image, 0x3c);
		Require(image, peOffset, 24);
		if (ReadUInt32(image, peOffset) != 0x00004550U) throw new InvalidDataException("The protected output is not a PE image.");
		int sectionCount = ReadUInt16(image, peOffset + 6);
		int optionalHeaderSize = ReadUInt16(image, peOffset + 20);
		int optionalHeader = peOffset + 24;
		int magic = ReadUInt16(image, optionalHeader);
		int dataDirectories = optionalHeader + (magic == 0x20b ? 112 : magic == 0x10b ? 96 : throw new InvalidDataException("Unsupported PE optional header."));
		uint clrRva = ReadUInt32(image, dataDirectories + 14 * 8);
		if (clrRva == 0) throw new InvalidDataException("The protected output has no CLR header.");
		int sectionTable = optionalHeader + optionalHeaderSize;
		int clrOffset = RvaToOffset(image, clrRva, sectionTable, sectionCount);
		uint metadataRva = ReadUInt32(image, clrOffset + 8);
		int metadataOffset = RvaToOffset(image, metadataRva, sectionTable, sectionCount);
		if (ReadUInt32(image, metadataOffset) != 0x424a5342U) throw new InvalidDataException("The CLR metadata root is invalid.");

		int versionLength = ReadInt32(image, metadataOffset + 12);
		int streamHeader = Align4(metadataOffset + 16 + versionLength);
		int streamCount = ReadUInt16(image, streamHeader + 2);
		streamHeader += 4;
		int userStringsOffset = -1;
		int userStringsSize = 0;
		for (int index = 0; index < streamCount; index++)
		{
			int relativeOffset = ReadInt32(image, streamHeader);
			int size = ReadInt32(image, streamHeader + 4);
			int nameStart = streamHeader + 8;
			int nameEnd = nameStart;
			while (nameEnd < image.Length && image[nameEnd] != 0) nameEnd++;
			if (nameEnd == image.Length) throw new InvalidDataException("A CLR metadata stream name is unterminated.");
			string name = Encoding.ASCII.GetString(image, nameStart, nameEnd - nameStart);
			streamHeader = Align4(nameEnd + 1);
			if (name == "#US")
			{
				userStringsOffset = metadataOffset + relativeOffset;
				userStringsSize = size;
			}
		}
		if (userStringsOffset < 0) throw new InvalidDataException("The CLR metadata has no #US string heap.");
		Require(image, userStringsOffset, userStringsSize);

		int rewritten = 0;
		int cursor = userStringsOffset + 1;
		int end = userStringsOffset + userStringsSize;
		while (cursor < end)
		{
			int length;
			int prefixLength;
			if (!TryReadCompressedUInt(image, cursor, end, out length, out prefixLength)) break;
			if (length == 0)
			{
				cursor += prefixLength;
				continue;
			}
			int payload = cursor + prefixLength;
			if (length < 1 || payload > end - length) throw new InvalidDataException("The #US string heap contains an invalid entry.");
			int textByteLength = length - 1;
			if ((textByteLength & 1) != 0) throw new InvalidDataException("The #US string heap contains invalid UTF-16 data.");
			string value = Encoding.Unicode.GetString(image, payload, textByteLength);
			string replacement;
			if (replacements.TryGetValue(value, out replacement))
			{
				byte[] bytes = Encoding.Unicode.GetBytes(replacement);
				if (bytes.Length != textByteLength) throw new InvalidOperationException("A GUI substitution changed the encoded length of '" + value + "'.");
				Buffer.BlockCopy(bytes, 0, image, payload, bytes.Length);
				Array.Clear(bytes, 0, bytes.Length);
				rewritten++;
			}
			cursor = payload + length;
		}
		if (rewritten == 0) throw new InvalidOperationException("No GUI literals were found in the protected managed string heap.");
		return rewritten;
	}

	private static bool TryReadCompressedUInt(byte[] data, int offset, int end, out int value, out int length)
	{
		value = 0;
		length = 0;
		if (offset >= end) return false;
		byte first = data[offset];
		if ((first & 0x80) == 0)
		{
			value = first;
			length = 1;
			return true;
		}
		if ((first & 0xc0) == 0x80)
		{
			if (offset > end - 2) return false;
			value = ((first & 0x3f) << 8) | data[offset + 1];
			length = 2;
			return true;
		}
		if ((first & 0xe0) == 0xc0)
		{
			if (offset > end - 4) return false;
			value = ((first & 0x1f) << 24) | (data[offset + 1] << 16) | (data[offset + 2] << 8) | data[offset + 3];
			length = 4;
			return true;
		}
		return false;
	}

	private static int RvaToOffset(byte[] image, uint rva, int sectionTable, int sectionCount)
	{
		for (int index = 0; index < sectionCount; index++)
		{
			int section = sectionTable + index * 40;
			Require(image, section, 40);
			uint virtualSize = ReadUInt32(image, section + 8);
			uint virtualAddress = ReadUInt32(image, section + 12);
			uint rawSize = ReadUInt32(image, section + 16);
			uint rawOffset = ReadUInt32(image, section + 20);
			uint span = Math.Max(virtualSize, rawSize);
			if (rva >= virtualAddress && (ulong)rva < (ulong)virtualAddress + span)
			{
				ulong result = (ulong)rawOffset + (rva - virtualAddress);
				if (result > int.MaxValue) break;
				Require(image, (int)result, 1);
				return (int)result;
			}
		}
		throw new InvalidDataException("A managed PE RVA could not be mapped to the file.");
	}

	private static int Align4(int value)
	{
		return checked((value + 3) & ~3);
	}

	private static ushort ReadUInt16(byte[] data, int offset)
	{
		Require(data, offset, 2);
		return (ushort)(data[offset] | data[offset + 1] << 8);
	}

	private static int ReadInt32(byte[] data, int offset)
	{
		return unchecked((int)ReadUInt32(data, offset));
	}

	private static uint ReadUInt32(byte[] data, int offset)
	{
		Require(data, offset, 4);
		return (uint)(data[offset] | data[offset + 1] << 8 | data[offset + 2] << 16 | data[offset + 3] << 24);
	}

	private static void Require(byte[] data, int offset, int count)
	{
		if (offset < 0 || count < 0 || offset > data.Length - count) throw new InvalidDataException("The managed PE image is truncated.");
	}
#else
	internal static int Rewrite(byte[] image, IEnumerable<string> visibleStrings) { return 0; }
#endif
}
