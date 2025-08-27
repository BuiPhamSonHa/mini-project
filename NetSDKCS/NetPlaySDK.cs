using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.InteropServices;
using System.ComponentModel;

namespace NetSDKCS
{
    public static class NETPlayClient
    {
        //public delegate int fRecordDataCBFun(int nPort, IntPtr pData, int mDataLen, int nOffset, IntPtr pUserData);
        public static bool PLAY_GetFreePort(ref int plPort)
        {
            bool result = PlaySDK.PLAY_GetFreePort(ref plPort);
            return result;
        }

        public static long PLAY_GetFileTime(int plPort)
        {
            long result = PlaySDK.PLAY_GetFileTime(plPort);
            return result;
        }

        public static bool PLAY_SetStreamOpenMode(int nPort, int nMode)
        {
            bool result = PlaySDK.PLAY_SetStreamOpenMode(nPort, nMode);
            return result;
        }

        public static bool PLAY_OpenStream(long nPort, IntPtr pFileHeadBuf, int nSize, int nBufPoolSize)
        {
            bool result = PlaySDK.PLAY_OpenStream(nPort, pFileHeadBuf, nSize, nBufPoolSize);
            return result;
        }

        public static bool PLAY_Play(int nPort, IntPtr hWnd)
        {
            bool result = PlaySDK.PLAY_Play(nPort, hWnd);
            return result;
        }

        public static bool PLAY_OpenFile(int nPort, string fileName)
        {
            bool result = PlaySDK.PLAY_OpenFile(nPort, fileName);
            return result;
        }
        public static bool PLAY_SetFileEndCallBack(int nPort, fpFileEndCBFun pFileEndCBFun)
        {
            bool result = PlaySDK.PLAY_SetFileEndCallBack(nPort, pFileEndCBFun);
            return result;
        }

        public static bool PLAY_InputData(int nPort, IntPtr pBuf, uint nSize)
        {
            bool result = PlaySDK.PLAY_InputData(nPort, pBuf, nSize);
            return result;
        }

        public static bool PLAY_StartDataRecord(int nPort, String sFileName, int iDataType)
        {
            bool result = PlaySDK.PLAY_StartDataRecord(nPort, sFileName, iDataType);
            return result;
        }
        public static bool PLAY_StartDataRecordEx(int nPort, String sFileName, int iDataType, fRecordDataCBFun fListenter, IntPtr pUserData)
        {
            bool result = PlaySDK.PLAY_StartDataRecordEx(nPort, sFileName, iDataType, fListenter, pUserData);
            return result;
        }
        public static bool PLAY_Stop(int nPort)
        {
            bool result = PlaySDK.PLAY_Stop(nPort);
            return result;
        }

        public static bool PLAY_ReleasePort(int nPort)
        {
            bool result = PlaySDK.PLAY_ReleasePort(nPort);
            return result;
        }

        public static bool PLAY_CloseStream(int nPort)
        {
            bool result = PlaySDK.PLAY_CloseStream(nPort);
            return result;
        }
        public static long PLAY_GetSourceBufferRemain(int nPort)
        {
            var result = PlaySDK.PLAY_GetSourceBufferRemain(nPort);
            return result;
        }
        public static long PLAY_GetBufferValue(int nPort, int bufferType)
        {
            var result = PlaySDK.PLAY_GetBufferValue(nPort, bufferType);
            return result;
        }
        public static bool PLAY_ResetSourceBuffer(int nPort)
        {
            bool result = PlaySDK.PLAY_ResetSourceBuffer(nPort);
            return result;
        }
        public static bool PLAY_ResetBuffer(int nPort, int bufferType)
        {
            bool result = PlaySDK.PLAY_ResetBuffer(nPort, bufferType);
            return result;
        }
        public static bool PLAY_CloseFile(int nPort)
        {
            bool result = PlaySDK.PLAY_CloseFile(nPort);
            return result;
        }

        public static bool PLAY_RefreshPlay(int nPort)
        {
            bool result = PlaySDK.PLAY_RefreshPlay(nPort);
            return result;
        }


        public static bool PLAY_SetDisplayRegion(int nPort, int nRegionNum, NET_RECT pSrcRect, IntPtr hDestWnd, bool bEnable)
        {
            bool result = PlaySDK.PLAY_SetDisplayRegion(nPort, nRegionNum, pSrcRect, hDestWnd, bEnable);
            return result;
        }

        public static bool PLAY_GetPictureSize(int nPort, ref int width, ref int height)
        {
            bool result = PlaySDK.PLAY_GetPictureSize(nPort, ref width, ref height);
            return result;
        }
        public static bool PLAY_RigisterDrawFunEx(int nPort, int nRegionNum, fDrawCBFunEx DrawCBFun, IntPtr nUser)
        {
            bool result = PlaySDK.PLAY_RigisterDrawFunEx(nPort, nRegionNum, DrawCBFun, nUser);
            return result;
        }

        public static bool PLAY_RigisterDrawFun(int nPort, fDrawCBFunEx DrawCBFun, IntPtr nUser)
        {
            bool result = PlaySDK.PLAY_RigisterDrawFun(nPort, DrawCBFun, nUser);
            return result;
        }

        public static bool PLAY_CatchPicEx(int nPort, string sFileName, int ePicfomat)
        {
            bool result = PlaySDK.PLAY_CatchPicEx(nPort, sFileName, ePicfomat);
            return result;
        }
        public static bool PLAY_SetPlaySpeed(int nPort, float fCoff)
        {
            bool result = PlaySDK.PLAY_SetPlaySpeed(nPort, fCoff);
            return result;
        }
        public static long PLAY_GetCurrentFrameRate(int nPort)
        {
            long result = PlaySDK.PLAY_GetCurrentFrameRate(nPort);
            return result;
        }

        public static long PLAY_GetPlayedTime(int nPort)
        {
            long result = PlaySDK.PLAY_GetPlayedTime(nPort);
            return result;
        }
        //public static long PLAY_GetFileTime(int nPort)
        //{
        //    long result = PlaySDK.PLAY_GetFileTime(nPort);
        //    return result;
        //}
        public static long PLAY_GetPlayedTimeEx(int nPort)
        {
            long result = PlaySDK.PLAY_GetPlayedTimeEx(nPort);
            return result;
        }

        public static long PLAY_SetPlayedTimeEx(int nPort, double time)
        {
            long result = PlaySDK.PLAY_SetPlayedTimeEx(nPort, time);
            return result;
        }
        public static bool PLAY_SetPlayPos(int nPort, float pos)
        {
            bool result = PlaySDK.PLAY_SetPlayPos(nPort, pos);
            return result;
        }
        public static float PLAY_GetPlayPos(int nPort)
        {
            float result = PlaySDK.PLAY_GetPlayPos(nPort);
            return result;
        }

        public static bool PLAY_Pause(int nPort, bool nPause)
        {
            bool result = PlaySDK.PLAY_Pause(nPort, nPause);
            return result;
        }

        public static bool PLAY_AntiAliasEnable(int nPort, bool bEnable)
        {
            bool result = PlaySDK.PLAY_AntiAliasEnable(nPort, bEnable);
            return result;
        }

        public static bool PLAY_SetPicQuality(int nPort, bool bHighQuality)
        {
            bool result = PlaySDK.PLAY_SetPicQuality(nPort, bHighQuality);
            return result;
        }
        public static bool PLAY_QueryInfo(int nPort, int cmdType, IntPtr buf, int bufLen, ref int returnlen)
        {
            bool result = PlaySDK.PLAY_QueryInfo(nPort, cmdType, buf, bufLen, ref returnlen);
            return result;
        }
        public static bool PLAY_SetDecCBStream(int nPort, int nStream)
        {
            bool result = PlaySDK.PLAY_SetDecCBStream(nPort, nStream);
            return result;
        }
        public static int PLAY_GetLastErrorEx()
        {
            int result = PlaySDK.PLAY_GetLastErrorEx();
            return result;
        }

        public static bool PLAY_SetDecCallBack(int nPort, fDecCBFun fDecCbFun)
        {
            bool result = PlaySDK.PLAY_SetDecCallBack(nPort, fDecCbFun);
            return result;
        }

        public static bool PLAY_SetDisplayCallBack(int nPort, fDisplayCBFun displayCbFun, IntPtr nUser)
        {
            bool result = PlaySDK.PLAY_SetDisplayCallBack(nPort, displayCbFun, nUser);
            return result;
        }
        public static bool PLAY_SetVisibleDecCallBack(int nPort, fVisibleDecCBFun fVisibleDecCbFun, IntPtr nUser)
        {
            bool result = PlaySDK.PLAY_SetVisibleDecCallBack(nPort, fVisibleDecCbFun, nUser);
            return result;
        }

        public static bool PLAY_SetVisibleDecodeCallBack(int nPort, fCBDecode fCbDecode, IntPtr nUser)
        {
            bool result = PlaySDK.PLAY_SetVisibleDecodeCallBack(nPort, fCbDecode, nUser);
            return result;
        }
    }

}
