using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhotoKiosk
{
    public class WebManager
    {
        public readonly Uri WebPage;
        public readonly List<Uri> AllowedWebPages;
        public WebManager(Uri webPage, List<Uri> allowedWebPages)
        {
            WebPage = webPage;
            AllowedWebPages = allowedWebPages;
        }

        public (bool, Uri) OnWebPageSourceChange(Uri to)
        {
            bool ok = AllowedWebPages.Contains(to);
    
            if (ok == false)
            {
                return (false, WebPage);
            }
            return (true, to);
        }
    }
}
