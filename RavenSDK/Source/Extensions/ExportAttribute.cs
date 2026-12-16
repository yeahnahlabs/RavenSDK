using System.Collections.Generic;
using System;


namespace RavenSDK
{
    public class ExportAttribute : Attribute
    {
        public string Label { get; }
        public ExportAttribute()
        {
            Label = "";
        }

        public ExportAttribute(string label)
        {
            Label = label;
        }
    }
}