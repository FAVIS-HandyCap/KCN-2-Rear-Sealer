using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
//using ActUtlType64Lib;

namespace FAVIS
{
    public class clsMelsec
    {
        private ActUtlType64Lib.ActUtlType64Class m_ReferencesUtlType;
        private ActProgType64Lib.ActProgType64Class ReferencesProgType;
        private ActSupportMsg64Lib.ActSupportMsg64Class ReferencesMsg;

        //public clsMelsec is_Melsec = new clsMelsec();

        #region Define

        private const int MELSEC_MAX_READ_ADDRESS_COUNT = 30;
        private const int MELSEC_MAX_WRITE_ADDRESS_COUNT = 10;

        public static int[] i_ReadData = new int[MELSEC_MAX_READ_ADDRESS_COUNT];
        public static int[] i_WriteData = new int[MELSEC_MAX_WRITE_ADDRESS_COUNT];

        public static string[] s_ReadDataAddress = new string[MELSEC_MAX_READ_ADDRESS_COUNT];
        public static string[] s_WriteDataAddress = new string[MELSEC_MAX_WRITE_ADDRESS_COUNT];

        string[] strDeviceList = new string[2];

        public static int[] i_WriteDataWord = new int[40];

        // Word
        private const int MELSEC_READ_MaxAddress_Count = 16;
        private const int MELSEC_WRITE_MaxAddress_Count = 40;

        public static string[] strSeqNum = new string[4];
        public static string[] strBody = new string[5];

        public static string tmpSeqBody;
        public static string[] tmpSeqArr = new string[4];
        public static string[] tmpBodyArr = new string[5];


        #endregion

        #region OPEN & CLOSE
        public bool Melsec_Open()
        {
            try
            {
                m_ReferencesUtlType = new ActUtlType64Lib.ActUtlType64Class();
                int iReturnCode;
                string strTmp;

                for (int i = 0; i < MELSEC_MAX_WRITE_ADDRESS_COUNT; i++)
                {
                    i_WriteData[i] = 0;
                }

                DeviceAddressSet(); //20211105 Test Melsec 번지수 지정

                m_ReferencesUtlType.ActLogicalStationNumber = 1;  //Station NO

                iReturnCode = m_ReferencesUtlType.Open();

                if (iReturnCode == 0)
                {
                    strTmp = i_WriteData[0].ToString();
                    // 데이터 초기화
                    for (int i = 0; i < MELSEC_MAX_WRITE_ADDRESS_COUNT; i++)
                    {
                        strTmp = strTmp + "," + i_WriteData[i].ToString();
                    }

                    return true;
                }
                else
                {
                    Thread.Sleep(200);
                    iReturnCode = m_ReferencesUtlType.Open();

                    return false;
                }
            }

            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.Print("[ERROR] " + ex.Message);
                return false;
            }
        }
        public void Melsec_Disconnect()
        {
            //20211105 Test Melsec 해제
            m_ReferencesUtlType = null;
            //m_ReferencesProgType = null;
            //m_ReferencesMsg = null;
            //20211105 Test Melsec 해제

            m_ReferencesUtlType.Close();
        }

        #endregion

        public void DeviceAddressSet()
        {
            //20211105 Test Melsec ReadAddress
            for (int i = 0; i < MELSEC_MAX_READ_ADDRESS_COUNT; i++)
            {
                s_ReadDataAddress[i] = "D" + (5000 + i).ToString();
            }

            /// Write 주소
            for (int i = 0; i < MELSEC_MAX_WRITE_ADDRESS_COUNT; i++)
            {
                s_WriteDataAddress[i] = "D" + (5100 + i).ToString();
            }
        }

        #region Write Address
        #region Write Address
        public void WriteData()
        {
            string sDeviceList;
            int iReturnCode;
            double[] dValue = new double[2];

            try
            {
                // 바이트 나눠서 비트로 사용시 필요
                //if (bOutBitRead == true) dValue[0] = dValue[0] + OutBitRead;
                //if (bOutBitCameraComplete == true) dValue[0] = dValue[0] + OutBitCameraComplete;
                //if (bOutBitLoadCellComplete == true) dValue[0] = dValue[0] + OutBitLoadCellComplete;
                //if (bOutBitPLCReadACK == true) dValue[0] = dValue[0] + OutBitPLCReadACK;
                //if (bOutBitCameraTriggerACK == true) dValue[0] = dValue[0] + OutBitCameraTriggerACK;
                //if (bOutBitLoadCellTriggerACK == true) dValue[0] = dValue[0] + OutBitLoadCellTriggerACK;
                //if (bOutBitReady == true) dValue[0] = dValue[0] + OutBitReady;
                //if (bOutBitHeart == true) dValue[0] = dValue[0] + OutBitHeart;

                sDeviceList = s_WriteDataAddress[0];

                for (int i = 1; i < MELSEC_MAX_WRITE_ADDRESS_COUNT; i++)
                {
                    sDeviceList = sDeviceList + "\n" + s_WriteDataAddress[i];
                }

                //bResetAck
                if (CGlobal.m_stWriteData.bResetAck == true)
                {
                    i_WriteData[0] = 1;
                }
                else
                {
                    i_WriteData[0] = 0;
                }

                //bOK & bNG
                if (CGlobal.m_stWriteData.bGlobalOK == true && CGlobal.m_stWriteData.bGlobalNG == false) //Result OK
                {
                    i_WriteData[1] = 1;
                }
                else if (CGlobal.m_stWriteData.bGlobalNG == true && CGlobal.m_stWriteData.bGlobalOK == false) //Result NG
                {
                    i_WriteData[1] = 2;
                }
                else if (CGlobal.m_stWriteData.bGlobalNG == false && CGlobal.m_stWriteData.bGlobalOK == false) //Recev...Reset
                {
                    i_WriteData[1] = 0;
                }

                //bInit
                if (CGlobal.m_stWriteData.bInit == true)
                {
                    i_WriteData[2] = 1;
                }
                else
                {
                    i_WriteData[2] = 0;
                }

                //bRunMode
                if (CGlobal.m_stWriteData.bRunMode == true)
                {
                    i_WriteData[3] = 1;
                }
                else
                {
                    i_WriteData[3] = 0;
                }

                //bAnyTimeReset
                if (CGlobal.m_stWriteData.bAnyTimeReset == true)
                {
                    i_WriteData[4] = 1;
                }
                else
                {
                    i_WriteData[4] = 0;
                }

                iReturnCode = m_ReferencesUtlType.WriteDeviceRandom(sDeviceList, MELSEC_MAX_WRITE_ADDRESS_COUNT, ref i_WriteData[0]);

                if (iReturnCode == 0)
                {
                    //Program.MainForm.PrintLog("Melsec Write Data Success!!!");
                }
                else
                {
                    //Program.MainForm.PrintLog("Melsec Write Data Fail!!!");
                    iReturnCode = m_ReferencesUtlType.Open();
                }
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.Print("[ERROR]" + ex.Message);
            }
        }

        public void WriteDataWord()
        {
            string sDeviceList;
            int iResult;
            int iTempLength;
            double[] dValue = new double[2];

            try
            {
                sDeviceList = "";

                for (int i = 0; i < 40; i++)
                {
                    i_WriteDataWord[i] = 0;
                }
            }

            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.Print("[ERROR]" + ex.Message);
                //Program.MainForm.m_bConnect_PLC_Client = false;
            }

        }
        #endregion

        public bool Write_ASCIIData_toPLC(string p_strDestAddr, string p_strData_toPLC, int p_ntMaxTextLength)
        {
            try
            {
                bool l_blTempResult = true;
                string l_strTempMemKind = p_strDestAddr.Substring(0, 1);

                string l_strTempAddr = p_strDestAddr.Substring(1, p_strDestAddr.Length - 1);
                int l_ntTempAddr = Convert.ToInt32(l_strTempAddr);

                //Write data from PLC
                string l_strTempWriteValue = p_strData_toPLC;

                double l_dlTempLength = (p_ntMaxTextLength + 1) / 2;
                double l_dlTempHalfLength = Math.Truncate(l_dlTempLength);

                for (int i = 0; i < l_dlTempHalfLength; i++)
                {
                    //Text to ASCII
                    char l_crHighByte, l_crLowByte;
                    int l_ntHighByte, l_ntLowByte;

                    if ((i * 2) < l_strTempWriteValue.Length)
                    {
                        l_crLowByte = Convert.ToChar(l_strTempWriteValue.Substring(i * 2, 1));
                        l_ntLowByte = Convert.ToInt32(l_crLowByte);
                    }
                    else
                    {
                        l_ntLowByte = 0;
                    }

                    if ((i * 2) + 1 < l_strTempWriteValue.Length)
                    {
                        l_crHighByte = Convert.ToChar(l_strTempWriteValue.Substring((i * 2) + 1, 1));
                        l_ntHighByte = Convert.ToInt32(l_crHighByte);
                    }
                    else
                    {
                        l_ntHighByte = 0;
                    }

                    //Binarization & Attatch two Text
                    string l_strBinLowByte = Convert.ToString(l_ntLowByte, 2).PadLeft(8, '0');
                    string l_strBinHighByte = Convert.ToString(l_ntHighByte, 2).PadLeft(8, '0');
                    string l_strAttatchedBin = l_strBinHighByte + l_strBinLowByte;

                    int l_ntTempWriteValue = Convert.ToInt32(l_strAttatchedBin, 2);

                    //Write data to PLC and Complete Sig.
                    //l_blTempResult &= WriteOneWord(l_strTempMemKind + (l_ntTempAddr + i).ToString(), l_ntTempWriteValue);
                }
                return l_blTempResult;
            }
            catch (Exception exc)
            {
                return false;
                //Program.MainForm.m_bConnect_PLC_Client = false;
            }
        }

        public void WriteDeviceRandom2(string p_strDestAddr, int p_Size, int p_Data) //20211105 Test Melsec WriteOneWord
        {
            int iReturnCode;
            int iNumber0Data;
            short[] arrDeviceValue;
            string szDeviceName;

            //szDeviceName = String.Join("\n", "D5000");
            //iNumber0Data = 2;
            arrDeviceValue = new short[p_Data];
            if (CGlobal.m_bNotebookMode == false)
            {
                try
                {
                    //iReturnCode = m_ReferencesUtlType.WriteDeviceRandom(p_strDestAddr, 1, p_Data); //WriteDeviceRandom , WriteDeviceBlock
                    iReturnCode = m_ReferencesUtlType.WriteDeviceRandom(p_strDestAddr, p_Size, p_Data);

                    if (iReturnCode == 0)
                    {

                    }
                    else
                    {

                        Melsec_Open();
                    }
                }
                catch (System.Exception ex)
                {
                    System.Diagnostics.Debug.Print("[ERROR] " + ex.Message);
                }
            }

        }


        //Test
        public void ReadOneWordData(string R_strDestAddr, int R_Data) //20211105 Test Melsec ReadOneWord
        {
            string sDeviceList;
            int iResult;

            try
            {
                iResult = m_ReferencesUtlType.ReadDeviceRandom(R_strDestAddr, 1, out R_Data);

                if (iResult == 0)
                {
                    if (R_Data == 1)
                    {
                        CGlobal.m_stReadDataAdd.nRunMode = 1;
                    }
                    else
                    {
                        CGlobal.m_stReadDataAdd.nRunMode = 0;
                    }
                }
                else
                {

                    Melsec_Open();
                }
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.Print("[ERROR] " + ex.Message);
                //Program.MainForm.m_bConnect_PLC_Client = false;
            }
        }
        //Test
        #region Read Address
        public void ReadData()
        {

            string sDeviceList;
            int iResult;
            if (CGlobal.m_bNotebookMode == false)
            {
                try
                {
                    sDeviceList = s_ReadDataAddress[0];

                    for (int i = 1; i < MELSEC_MAX_READ_ADDRESS_COUNT; i++)
                    {
                        sDeviceList = sDeviceList + "\n" + s_ReadDataAddress[i];
                    }

                    iResult = m_ReferencesUtlType.ReadDeviceBlock("D5000", MELSEC_MAX_READ_ADDRESS_COUNT, out i_ReadData[0]);

                    if (iResult == 0)
                    {
                        //nReset D5200 Glass Center
                        if (i_ReadData[0] > 0)
                        {
                            CGlobal.m_stReadDataAdd.nReset = 1;
                        }
                        else
                        {
                            CGlobal.m_stReadDataAdd.nReset = 0;
                        }

                        //nMove D5201 Robot Moving
                        if (i_ReadData[1] > 0)
                        {
                            CGlobal.m_stReadDataAdd.nMove = 1;
                        }
                        else
                        {
                            CGlobal.m_stReadDataAdd.nMove = 0;
                        }

                        //nTrigger D5202 Sealer On=1, Off=0
                        if (i_ReadData[2] > 0)
                        {
                            CGlobal.m_stReadDataAdd.nTrigger = 1;
                        }
                        else
                        {
                            CGlobal.m_stReadDataAdd.nTrigger = 0;
                        }

                        //nComplete D5203 Primer 도포완료 
                        if (i_ReadData[3] > 0)
                        {
                            CGlobal.m_stReadDataAdd.nComplete = 1;
                            CGlobal.m_stReadDataAdd.bCompleteCheck = true;

                        }
                        else
                        {
                            CGlobal.m_stReadDataAdd.nComplete = 0;
                        }

                        //nComplete D5204
                        if (i_ReadData[4] > 0)
                        {
                            CGlobal.m_stReadDataAdd.nNumOfSection = i_ReadData[4];
                        }
                        else
                        {
                            CGlobal.m_stReadDataAdd.nNumOfSection = 0;
                        }

                        //nModelNum D5212
                        if (i_ReadData[12] > 0)
                        {
                            CGlobal.m_stReadDataAdd.nModelNum = i_ReadData[12];
                        }
                        else
                        {
                            CGlobal.m_stReadDataAdd.nModelNum = 0;
                            //Program.MainForm.labelCarType.Text = i_ReadData[12].ToString();
                        }

                        //CGlobal.m_stReadDataAdd.strSeqNumber = "";
                        //////20211109 Test 1워드에 1문자열
                        //for (int i = 0; i <= 3; i++)
                        //{
                        //    strSeqNum[i] = i_ReadData[13 + i].ToString();
                        //    tmpSeqArr[i] = strSeqNum[i];
                        //    //tmpSeqArr[i] = ConvertBinToAsc(strSeqNum[i]);
                        //    CGlobal.m_stReadDataAdd.strSeqNumber = CGlobal.m_stReadDataAdd.strSeqNumber + tmpSeqArr[i];
                        //}

                        //CGlobal.m_stReadDataAdd.strSeqNumber = (tmpSeqArr[0]).Trim();
                        //Program.MainForm.labelSeqNum.Text = CGlobal.m_stReadDataAdd.strSeqNumber;
                        //CGlobal.m_stReadDataAdd.strSeqNumber = "";
                        //for (int i = 0; i < 3; i++)
                        //{
                        //    CGlobal.m_stReadDataAdd.strSeqNumber = CGlobal.m_stReadDataAdd.strSeqNumber + (Char)i_ReadData[13 + i];
                        //}
                        //CGlobal.m_stReadDataAdd.strSeqNumber = CGlobal.m_stReadDataAdd.strSeqNumber.Trim().Replace("\0", "");




                        for (int i = 0; i < 5; i++)
                        {

                            strBody[i] = i_ReadData[17 + i].ToString();
                            tmpBodyArr[i] = ConvertBinToAsc(strBody[i]);

                        }

                        CGlobal.m_stReadDataAdd.strBodyNumber = (tmpBodyArr[0] + tmpBodyArr[1] + tmpBodyArr[2] + tmpBodyArr[3] + tmpBodyArr[4]).Trim();
                        Program.MainForm.labelBodyNum.Text = CGlobal.m_stReadDataAdd.strBodyNumber;
                        //CGlobal.m_stReadDataAdd.strBodyNumber = "";
                        //for (int i = 0; i < 10; i++)
                        //{
                        //    CGlobal.m_stReadDataAdd.strBodyNumber = CGlobal.m_stReadDataAdd.strBodyNumber + (Char)i_ReadData[17 + i];
                        //}

                        //CGlobal.m_stReadDataAdd.strBodyNumber = CGlobal.m_stReadDataAdd.strBodyNumber.Trim().Replace("\0", "");
                    }
                    else
                    {
                        Melsec_Open();
                    }
                }
                catch (System.Exception ex)
                {
                    System.Diagnostics.Debug.Print("[ERROR] " + ex.Message);
                    //Program.MainForm.m_bConnect_PLC_Client = false;
                }
            }
        }
        #endregion

        public string ConvertBinToAsc(string tmpStr)
        {
            tmpStr = Convert.ToString(Convert.ToInt32(tmpStr), 2).PadLeft(8, '0');

            //int tmpStrleng = tmpStr.Length % 8;
            int tmpStrleng = tmpStr.Length;
            int Mleng;
            string MZero = "0";

            if (tmpStrleng != 16)
            {
                Mleng = 16 - tmpStrleng;
                for (int i = 0; i < Mleng - 1; i++)
                {
                    MZero += MZero;
                }
                //tmpStr = "0" + tmpStr;
                tmpStr = MZero + tmpStr;
            }

            int nbytes = tmpStr.Length / 8;
            byte[] outBytes = new byte[nbytes];
            string[] tmpResult = new string[nbytes];

            for (int i = 0; i < nbytes; i++)
            {
                string binStr = tmpStr.Substring(i * 8, 8);
                outBytes[i] = (byte)Convert.ToInt32(binStr, 2);
                tmpResult[i] = Convert.ToString(Convert.ToChar(outBytes[i]));
                if (tmpResult[i] == null)
                {
                    tmpResult[i] = "";
                }
            }

            tmpSeqBody = tmpResult[1] + tmpResult[0];

            return tmpSeqBody;
        }
        #endregion
    }
}
