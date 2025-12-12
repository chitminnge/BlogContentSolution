using System.Text.RegularExpressions;

namespace BlogContent.Helpers
{

   // this is post.PostContent validation 
    public static class RemoveHtmlTagHelper
    {
        public static string RemoveHtmlTags(string input)
        {
            return Regex.Replace(input, "<.*?>| &.*?;", string.Empty);
        }
     
    }
}
