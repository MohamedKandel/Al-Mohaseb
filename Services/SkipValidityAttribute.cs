using System;

namespace Al_Mohaseb_API.Services;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class SkipValidityAttribute : Attribute { }