// 双语助手：英文默认，language 以 zh 开头时显示中文。
namespace Necropolis;

internal static class NecropolisLang
{
    internal static bool Zh;
    internal static string T(string en, string zh) => Zh ? zh : en;
}

// 供共享根文件 NecropolisCoffinFilter.cs（同时编译进服务端与客户端程序集）使用：
// 服务端侧转发到 NecropolisLang.T（服务端 language 设置）；客户端侧由 Client/NecropolisClientLang.cs 提供同名实现。
internal static class NecropolisClientLang
{
    internal static bool IsZh() => NecropolisLang.Zh;
    internal static string T(string en, string zh) => NecropolisLang.T(en, zh);
}
