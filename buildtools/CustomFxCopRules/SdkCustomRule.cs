using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.FxCop.Sdk;

namespace CustomFxCopRules
{
    internal abstract class SdkCustomRule : BaseIntrospectionRule
    {
        protected SdkCustomRule(string ruleName)
            : base(ruleName, "CustomFxCopRules.CustomFxCopRulesMetadata", typeof(SdkCustomRule).Assembly)
        { }
    }
}
