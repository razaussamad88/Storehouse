using Common;
using DataLayer;
using System;

namespace BusinessLayer
{
    public static class CodeGenerator
    {
        public static string[] ECodeTypeStr = { "P", "S", "VO", "VI", "GRN", "PR", "GRP", "PRP", "IL" };
        public static string[] SequenceName = {
            "PRODUCT_CODE", "SUPPLIER_CODE", "VENDOR_ORDER", "VENDOR_INVOICE",
            "GRN", "PURCHASE_RETURN", "GOODS_RECEIVED_PAYMENT_SLIP", "PURCHASE_RETURN_PAYMENT_SLIP",
            "INVENTORY_LOT"
        };

        public static string GetCode(ECodeType codeType)
        {
            string retCode = String.Empty;
            int CODE_LEN = 5;
            int seqNum = RepositoryManager.GetCounter(SequenceName[(int)codeType].ToUpper());

            switch (codeType)
            {
                case ECodeType.Product:
                    CODE_LEN = 3; break;
            }

            retCode = seqNum.ToString("X").PadLeft(CODE_LEN, '0').Substring(0, CODE_LEN);
            retCode = ECodeTypeStr[(int)codeType] + "-" + retCode;

            return retCode;
        }
    }
}
