using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public static class ErrorMessage
    {
        public const string MaxlenghtMessage = "{0} نباید بیشتر از {1} کاراکتر باشد";
        public const string MinlenghtMessage = "{0} نباید کمتر از {1} کاراکتر باشد";
        public const string RequiredMessage = "{0} را وارد نمایید";
        public const string RequiredMessageSelect = "{0} را انتخاب نمایید";
        public const string RegularMessage = "قالب {0} را وارد نمایید";
        public const string NationalId = "{0} را وارد نمایید";
        public const string Mobile = "{0} نادرست است";
        public const string Email = "{0} نادرست است";
        public const string Img = "فرمت {0} نادرست است";
        public const string Url = "فرمت {0} نادرست است";
    }
}
