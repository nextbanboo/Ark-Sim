using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerCartInfo
{
    public Cart battleCar;
    public Cart exhibitionCar;
    public Dictionary<string, CompInfo> accessories;

    [Rva(0x2252d40)] public PlayerCartInfo() { throw new NoImpl(0x2252d40); }

    public partial class Cart : Dictionary<CartComponents.CartAccessoryPos, string>
    {
        [Rva(0x2246ef0)] public Cart() { throw new NoImpl(0x2246ef0); }
    }

    public partial class CompInfo
    {
        public string id;
        public int num;

        [Rva(0x52acc0)] public CompInfo() { }
    }
}
