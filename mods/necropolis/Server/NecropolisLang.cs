// 双语助手：英文默认，language 以 zh 开头时显示中文。
namespace Necropolis;

internal static class NecropolisLang
{
    internal static bool Zh;
    internal static string T(string en, string zh) => Zh ? zh : en;
}
