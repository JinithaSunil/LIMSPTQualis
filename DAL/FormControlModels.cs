using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LIMS.DAL
{
    public class FormControl
    {
        public string Type { get; set; }
        public string Label { get; set; }
        public string Name { get; set; }
        public string Placeholder { get; set; }
        public string HelpText { get; set; }
        public bool Required { get; set; }
        public List<ControlOption> Options { get; set; }
        public string CssClass { get; set; }
        public string ImageSrc { get; set; }
        public string AcceptFileTypes { get; set; }
        public string DefaultValue { get; set; }
    }

    public class ControlOption
    {
        public string Value { get; set; }
        public string Text { get; set; }
        public bool Selected { get; set; }
    }


}