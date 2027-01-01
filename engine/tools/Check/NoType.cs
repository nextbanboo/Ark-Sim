// Types missing from the skeleton still need a slot when used as dictionary keys, so they must not be dropped
using System.Reflection;
namespace Check;
public sealed class NoType : TypeDelegator
{
    static readonly Dictionary<string, NoType> all = new(); readonly string n;
    NoType(string n) : base(typeof(void)) { this.n = n; }
    public static NoType Of(string n) { lock (all) return all.TryGetValue(n, out var t) ? t : all[n] = new NoType(n); }
    public override string Name => n; public override string FullName => n; public override string ToString() => n;
    public override int GetHashCode() => n.GetHashCode(); public override bool Equals(Type o) => ReferenceEquals(this, o); public override bool Equals(object o) => ReferenceEquals(this, o); public override Type UnderlyingSystemType => this;
}
