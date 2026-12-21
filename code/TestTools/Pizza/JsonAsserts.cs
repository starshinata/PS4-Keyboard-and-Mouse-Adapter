using FluentAssertions;
using JsonDiffPatchDotNet;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Pizza.TestTools
{
    public class JsonAsserts
    {
        public static void JsonsBeEquivalent(string actual, string expected)
        {
            var jdp = new JsonDiffPatch();
            var diff = jdp.Diff(
                JToken.Parse(expected),
                JToken.Parse(actual));

            if(diff != null){
                Assert.Fail("JSONs are different. Differences {0}",diff);
            }
        }
    }
}
