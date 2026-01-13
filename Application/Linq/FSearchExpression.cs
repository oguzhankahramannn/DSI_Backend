namespace DsiTelefonRehberiDDD.Application.Linq
{
    public class FSearchExpression
    {
        public  string? PropName { get; set; } // Filtrelenecek alan adı
        public ESearchOperator SearchOperator { get; set; } // Operatör eşitti büyüktür vs
        public ESearchAndOrOperator SearchAndOrOperator { get; set; } // AND or gibi operatörler
        public object? Value1 { get; set; } // Karşılaştırılacak 1. değer
        public object? Value2 { get; set; } // Opsiyonel 2. değer (Between gibi filtreler için)

        public FSearchExpression() { }

        public FSearchExpression(string pPropName, ESearchOperator pOperator, object pValue1, object pValue2 = null)
        {
            this.PropName = pPropName;
            this.SearchOperator = pOperator;
            this.Value1 = pValue1;
            this.Value2 = pValue2;
            this.SearchAndOrOperator = ESearchAndOrOperator.AND;
        }

        public FSearchExpression(string pPropName, ESearchOperator pOperator, ESearchAndOrOperator pAndOrOperator, object pValue1, object pValue2 = null)
        {
            this.PropName = pPropName;
            this.SearchOperator = pOperator;
            this.Value1 = pValue1;
            this.Value2 = pValue2;
            this.SearchAndOrOperator = pAndOrOperator;
        }

        public string SearchOperatorStr
        {
            get
            {
                return SearchOperator switch
                {
                    ESearchOperator.Equal => " = ",
                    ESearchOperator.NotEqual => " <> ",
                    ESearchOperator.LessThan => " < ",
                    ESearchOperator.LessThanOrEqualTo => " <= ",
                    ESearchOperator.GreaterThan => " > ",
                    ESearchOperator.GreaterThanOrEqualTo => " >= ",
                    ESearchOperator.StartWith => " starts with ",
                    ESearchOperator.EndWith => " ends with ",
                    ESearchOperator.FullLike => " contains ",
                    ESearchOperator.NotStartWith => " not starts with ",
                    ESearchOperator.NotEndWith => " not ends with ",
                    ESearchOperator.NotFullLike => " not contains ",
                    _ => " = ",
                };
            }
        }

        public string SearchAndOrOperatorStr => SearchAndOrOperator == ESearchAndOrOperator.OR ? " OR " : " AND ";
    }

    public enum ESearchOperator
    {
        Equal = 0,
        NotEqual = 1,
        LessThan = 2,
        LessThanOrEqualTo = 3,
        GreaterThan = 4,
        GreaterThanOrEqualTo = 5,
        StartWith = 6,
        EndWith = 7,
        FullLike = 8,
        NotStartWith = 9,
        NotEndWith = 10,
        NotFullLike = 11,
        Between = 12
    }

    public enum ESearchAndOrOperator
    {
        AND = 0,
        OR = 1
    }
}
