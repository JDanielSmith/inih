global using ConstVoidPointer = Crt.ConstPointer<Crt.Void>;
global using VoidPointer = Crt.Pointer<Crt.Void>;

using Crt;
using static Crt.stdio;
using static Crt.stdlib;
using static Crt.@string;
using static inih.ini;

namespace Test_inih;

#pragma warning disable CS8981 // The type name only contains lower-cased ascii characters. Such names may become reserved for the language.
#pragma warning disable IDE1006 // Naming Styles
internal static partial class unittest
{
	static readonly int[] User_ = [default]; 	static ref int User => ref User_[0];
	static readonly char[] Prev_section = new char[50];

#if INI_HANDLER_LINENO
	int dumper(void* user, const char* section, const char* name,
			   const char* value, int lineno)
#else
	static int dumper(VoidPointer user, ConstPointer<char> section, ConstPointer<char> name,
		   ConstPointer<char> value)
#endif
	{
		User = x((Pointer<int>?)user);
		if (!name || (bool)strcmp(section, Prev_section))
		{
			printf("... [%s]\n", section);
			strncpy(Prev_section, section, @sizeof(Prev_section));
			Prev_section[@sizeof(Prev_section) - 1] = '\0';
		}
		if (!name)
		{
			return 1;
		}

#if INI_HANDLER_LINENO
	printf("... %s%s%s;  line %d\n", name, value ? "=" : "", value ? value : "", lineno);
#else
		printf("... %s%s%s;\n", name, value ? "=" : "", value ? value : "");
#endif

		if (!value)
		{
			/* Happens when INI_ALLOW_NO_VALUE=1 and line has no value (no '=' or ':') */
			return 1;
		}

		return strcmp(name, "user") == 0 && strcmp(value, "parse_error") == 0 ? 0 : 1;
	}


	static int parse(ConstPointer<char> fname) =>  parse_(fname);
	static int parse_(ConstPointer<char> fname) => parse_impl_.Invoke(fname);
	static class parse_impl_
	{
		static readonly int[] u_ = [100]; static ref int u => ref u_[0];
		static internal int Invoke(ConstPointer<char> fname)
		{
			int e;
			Prev_section[0] = '\0';
			e = ini_parse(fname, dumper, AddressOf(u_));
			printf("%s: e=%d user=%d\n", fname, e, User);
			u++;
			return e;
		}

	}

	internal static int parse(string fname)
	{
		return parse_(fname);
	}
}
