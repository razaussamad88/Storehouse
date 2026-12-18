using DataLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public enum ECodeType { Product = 0, Supplier, VO, VI, GRN, PurchaseReturn, VPS, VPR }

    public static class CodeGenerator
    {
        public static string[] ECodeTypeStr = { "P", "S", "VO", "VI", "GRN", "PR", "VPS", "VPB" };
        public static string[] SequenceName = { "PURCHASE_ORDER_CODE", "SUPPLIER_CODE", "VENDOR_ORDER_CODE" };

        public static string GetCode(ECodeType codeType)
        {
            string retCode = String.Empty;

            int seqNum = RepositoryManager.GetCounter(SequenceName[(int)codeType].ToUpper());
            retCode = (seqNum + 1).ToString("X").PadLeft(5, '0');
            retCode = ECodeTypeStr[(int)codeType] + "-" + retCode;

            return retCode;
        }
    }
}
