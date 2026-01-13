using System.Collections.Generic;

namespace DsiTelefonRehberiDDD.Application.Linq
{
    public class FGetEntityExpression
    {
        public int MaxResultCount { get; set; } = 0;
        public int SkipCount { get; set; } = 0;
        public string OrderBy { get; set; } = "Id ASC";
        public List<FSearchExpression> SearchExpressionList { get; set; } = new();

        public void AddSearchExpression(string propName, ESearchOperator op, object value1, object? value2 = null)
        {
            SearchExpressionList.Add(new FSearchExpression(propName, op, value1, value2));
        }

        public void AddSearchExpression(string propName, ESearchOperator op, ESearchAndOrOperator andOr, object value1, object? value2 = null)
        {
            SearchExpressionList.Add(new FSearchExpression(propName, op, andOr, value1, value2));
        }
    }
}
