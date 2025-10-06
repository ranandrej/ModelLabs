using FTN.Common;
using FTN.Services.NetworkModelService.DataModel.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;

namespace FTN.Services.NetworkModelService.DataModel.MarketManagement
{
    public class Reason : IdentifiedObject
    {
        private string code = string.Empty;
        private string text = string.Empty;

        private List<long> marketDocuments = new List<long>();
        private List<long> tss = new List<long>();

        public Reason(long globalId) : base(globalId) 
        {

        }

        public string Code
        {
            get { return code; }
            set { code = value; }
        }

        public string Text
        {
            get { return text; }
            set { text = value; }
        }

        public List<long> MarketDocumentS
        {
            get
            {
                return marketDocuments;
            }

            set
            {
                marketDocuments = value;
            }
        }

        public List<long> Tss
        {
            get
            {
                return tss;
            }

            set
            {
                tss = value;
            }
        }

        public override bool Equals(object obj)
        {
            if (base.Equals(obj)) 
            {
                Reason x = (Reason)obj;
                return (x.code == this.code &&
                    x.text == this.text &&
                    CompareHelper.CompareLists(x.marketDocuments, this.marketDocuments, true) &&
                    CompareHelper.CompareLists(x.tss, this.tss, true));
            }
            else
            {
                return false;
            }
        }

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        #region IAccess implementation

        public override bool HasProperty(ModelCode t)
        {
            switch (t)
            {
                case ModelCode.REASON_CODE:
                case ModelCode.REASON_TEXT:
                case ModelCode.REASON_MARKETDOCUMENTS:
                case ModelCode.REASON_TSS:
                    return true;

                default:
                    return base.HasProperty(t);
            }
        }

        public override void GetProperty(Property property)
        {
            switch (property.Id)
            {
                case ModelCode.REASON_CODE:
                    property.SetValue(code);
                    break;

                case ModelCode.REASON_TEXT:
                    property.SetValue(text);
                    break;

                case ModelCode.REASON_MARKETDOCUMENTS:
                    property.SetValue(marketDocuments);
                    break;

                case ModelCode.REASON_TSS:
                    property.SetValue(tss); 
                    break;

                default:
                    base.GetProperty(property);
                    break;
            }
        }

        public override void SetProperty(Property property)
        {
            switch (property.Id)
            {
                case ModelCode.REASON_CODE:
                    code = property.AsString();
                    break;

                case ModelCode.REASON_TEXT:
                    text = property.AsString();
                    break;

                default:
                    base.SetProperty(property);
                    break;
            }
        }

        #endregion IAccess implementation

        #region IReference implementation

        public override bool IsReferenced
        {
            get
            {
                return marketDocuments.Count > 0 || tss.Count > 0 || base.IsReferenced;
            }
        }

        public override void GetReferences(Dictionary<ModelCode, List<long>> references, TypeOfReference refType)
        {
            if (marketDocuments != null && marketDocuments.Count > 0 && (refType == TypeOfReference.Target || refType == TypeOfReference.Both))
            {
                references[ModelCode.REASON_MARKETDOCUMENTS] = marketDocuments.GetRange(0, marketDocuments.Count);
            }

            if (tss != null && tss.Count > 0 && (refType == TypeOfReference.Target || refType == TypeOfReference.Both))
            {
                references[ModelCode.REASON_TSS] = tss.GetRange(0, tss.Count);
            }

            base.GetReferences(references, refType);
        }

        public override void AddReference(ModelCode referenceId, long globalId)
        {
            switch(referenceId)
            {
                case ModelCode.MARKETDOCUMENT_REASON:
                    marketDocuments.Add(globalId);
                    break;
                case ModelCode.TIMESERIES_REASON:
                    tss.Add(globalId);
                    break;

                default:
                    base.AddReference(referenceId, globalId);
                    break;
            }
        }

        public override void RemoveReference(ModelCode referenceId, long globalId)
        {
            switch (referenceId)
            {
                case ModelCode.MARKETDOCUMENT_REASON:
                    if (marketDocuments.Contains(globalId))
                    {
                        marketDocuments.Remove(globalId);
                    }
                    else
                    {
                        CommonTrace.WriteTrace(CommonTrace.TraceWarning, "Entity (GID = 0x{0:x16}) doesn't contain reference 0x{1:x16}.", this.GlobalId, globalId);
                    }

                    break;

                case ModelCode.TIMESERIES_REASON:
                    if (tss.Contains(globalId))
                    {
                        tss.Remove(globalId);
                    }
                    else
                    {
                        CommonTrace.WriteTrace(CommonTrace.TraceWarning, "Entity (GID = 0x{0:x16}) doesn't contain reference 0x{1:x16}.", this.GlobalId, globalId);
                    }

                    break;

                default:
                    base.RemoveReference(referenceId, globalId);
                    break;
            }
        }


        #endregion IReference implementation
    }
}
