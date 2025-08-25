using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SharedObjects
{
    [Serializable]
    public class CRCSignatureRequestArgs
    {
        public CRCSignatureRequestArgs(byte[] dataToBeSigned)
        {
            _dataToBeSigned = dataToBeSigned;
        }

        public byte[] DataToBeSigned
        {
            get { return _dataToBeSigned; }
            set { _dataToBeSigned = value; }
        }

        public byte[] Signature
        {
            get { return _signature; }
            set { _signature = value; }
        }

        private byte[] _dataToBeSigned;
        private byte[] _signature;
    }
}
