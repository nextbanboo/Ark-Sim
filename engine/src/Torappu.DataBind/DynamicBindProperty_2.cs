using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.DataBind;

public partial class DynamicBindProperty<TProp, TValue> : BindProperty<TValue> where TProp : IBindProperty
{
    static readonly bool _reg = UnityEngine._Statics.Reg(typeof(DynamicBindProperty<TProp, TValue>));
    public static List<IDataBinder> s_traverseCache;
    public List<IDataBinder> m_dynamicBinders;

    public void Bind<TBinder>(TBinder binder) where TBinder : DataBinder<TProp> { throw new NoImpl(0x0); }
    public void _BindImpl(IDataBinder binder) { throw new NoImpl(0x0); }
    public void Unbind<TBinder>(TBinder binder) where TBinder : DataBinder<TProp> { throw new NoImpl(0x0); }
    public void _UnbindImpl(IDataBinder binder) { throw new NoImpl(0x0); }
    public void BindPlain<TPlainBinder>(TPlainBinder binder) where TPlainBinder : PlainClassDataBinder<TProp> { throw new NoImpl(0x0); }
    public void UnbindPlain<TPlainBinder>(TPlainBinder binder) where TPlainBinder : PlainClassDataBinder<TProp> { throw new NoImpl(0x0); }
    public override void LuaDataBinder_AddOrRemove(LuaDataBinder luaDataBinder, bool add) { throw new NoImpl(0x0); }
    public override void Update(DataBindSystem system) { throw new NoImpl(0x0); }
    public DynamicBindProperty() { throw new NoImpl(0x0); }
    static DynamicBindProperty() { } // .cctor 0x0: static data is imported from original memory
}
