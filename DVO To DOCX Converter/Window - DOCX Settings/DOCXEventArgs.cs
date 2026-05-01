using System;

namespace DVO_To_DOCX_Converter
{
    public class DOCXEventArgs(bool canClose = true) : EventArgs
    {
        public bool CanClose { get; private set; } = canClose;
    }
}
