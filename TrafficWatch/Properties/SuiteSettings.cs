using System.Configuration;
namespace TrafficWatch.Properties;
internal sealed partial class Settings {
    [UserScopedSetting, DefaultSettingValue("False")]
    public bool WebServerEnabled { get => (bool)this[nameof(WebServerEnabled)]; set => this[nameof(WebServerEnabled)]=value; }
    [UserScopedSetting, DefaultSettingValue("8098")]
    public int HttpPort { get => (int)this[nameof(HttpPort)]; set => this[nameof(HttpPort)]=value; }
    [UserScopedSetting, DefaultSettingValue("False")]
    public bool SecurityEnabled { get => (bool)this[nameof(SecurityEnabled)]; set => this[nameof(SecurityEnabled)]=value; }
    [UserScopedSetting, DefaultSettingValue("")]
    public string SecurityToken { get => (string)this[nameof(SecurityToken)]; set => this[nameof(SecurityToken)]=value; }
    [UserScopedSetting, DefaultSettingValue("127.0.0.1")]
    public string AllowedIPs { get => (string)this[nameof(AllowedIPs)]; set => this[nameof(AllowedIPs)]=value; }
    [UserScopedSetting, DefaultSettingValue("fa")]
    public string Language { get => (string)this[nameof(Language)]; set => this[nameof(Language)]=value; }
}