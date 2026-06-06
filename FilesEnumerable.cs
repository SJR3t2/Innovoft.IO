using System.Collections;
using System.Collections.Generic;
using System.IO;

namespace Innovoft.IO;

public class FilesEnumerable : IEnumerable<string>
{
	protected string path;
	protected string pattern;
	protected SearchOption option;

	public FilesEnumerable()
	{
	}

	public FilesEnumerable(string path, string pattern, SearchOption option)
	{
		this.path = path;
		this.pattern = pattern;
		this.option = option;
	}

	public string Path { get => path; set => path = value; }

	public string Pattern { get => pattern; set => pattern = value; }

	public SearchOption Option { get => option; set => option = value; }

	public IEnumerator<string> GetEnumerator()
	{
		var enumerable = Directory.EnumerateFiles(path, pattern, option);
		var enumerator = enumerable.GetEnumerator();
		return enumerator;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
