
// if the OS is linux open this define when compile the library.﻿ and if the OS is linux 64bit open define LINUX_X64 in the NetSDKStruct.cs file.
// 如果系统是Linux请打开下面的宏,如果是Linux 64位,请把NetSDKStruct.cs中的宏也打开.
//#define LINUX  
﻿
using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.InteropServices;
using System.IO;
using static NetSDKCS.NETPlayClient;

namespace NetSDKCS
{
    internal static class PlaySDK
    {
#if(LINUX)
        const string LIBRARYNETSDK = "libdhnetsdk.so";
#else
        public const string LIBRARYNETSDK = @"libs/dhplay.dll";
#endif


        [DllImport(LIBRARYNETSDK)]
        public static extern bool PLAY_GetFreePort(ref int plPort);
        [DllImport(LIBRARYNETSDK)]
        public static extern long PLAY_GetFileTime(int plPort);

        [DllImport(LIBRARYNETSDK)]
        public static extern bool PLAY_SetStreamOpenMode(int nPort, int nMode);

        [DllImport(LIBRARYNETSDK)]
        public static extern bool PLAY_OpenStream(long nPort, IntPtr pFileHeadBuf, int nSize, int nBufPoolSize);

        [DllImport(LIBRARYNETSDK)]
        public static extern bool PLAY_Play(int nPort, IntPtr hWnd);

        [DllImport(LIBRARYNETSDK)]
        public static extern bool PLAY_OpenFile(int nPort, string fileName);

        [DllImport(LIBRARYNETSDK)]
        public static extern bool PLAY_InputData(int nPort, IntPtr pBuf, uint nSize);

        [DllImport(LIBRARYNETSDK)]
        public static extern bool PLAY_SetFileEndCallBack(int nPort, fpFileEndCBFun pFileEndCBFun);

        [DllImport(LIBRARYNETSDK)]
        public static extern bool PLAY_Stop(int nPort);

        [DllImport(LIBRARYNETSDK)]
        public static extern bool PLAY_CloseStream(int nPort);
        [DllImport(LIBRARYNETSDK)]
        public static extern long PLAY_GetSourceBufferRemain(int nPort);
        [DllImport(LIBRARYNETSDK)]
        public static extern long PLAY_GetBufferValue(int nPort, int bufferType);
        [DllImport(LIBRARYNETSDK)]
        public static extern bool PLAY_ResetSourceBuffer(int nPort);
        [DllImport(LIBRARYNETSDK)]
        public static extern bool PLAY_ResetBuffer(int nPort, int bufferType);

        [DllImport(LIBRARYNETSDK)]
        public static extern bool PLAY_ReleasePort(int nPort);

        [DllImport(LIBRARYNETSDK)]
        public static extern bool PLAY_CloseFile(int nPort);

        [DllImport(LIBRARYNETSDK)]
        public static extern bool PLAY_StartDataRecord(int nPort, String sFileName, int iDataType);

        [DllImport(LIBRARYNETSDK)]
        public static extern bool PLAY_StartDataRecordEx(int nPort, String sFileName, int iDataType, fRecordDataCBFun fListenter, IntPtr pUserData);

        [DllImport(LIBRARYNETSDK)]
        public static extern bool PLAY_RefreshPlay(int nPort);

        [DllImport(LIBRARYNETSDK)]
        public static extern bool PLAY_SetDisplayRegion(int nPort, int nRegionNum, NET_RECT pSrcRect, IntPtr hDestWnd, bool bEnable);
        [DllImport(LIBRARYNETSDK)]
        public static extern bool PLAY_GetPictureSize(int nPort, ref int width, ref int height);

        [DllImport(LIBRARYNETSDK)]
        public static extern bool PLAY_RigisterDrawFunEx(int nPort, int nRegionNum, fDrawCBFunEx DrawCBFun, IntPtr nUser);

        [DllImport(LIBRARYNETSDK)]
        public static extern bool PLAY_RigisterDrawFun(int nPort, fDrawCBFunEx DrawCBFun, IntPtr nUser);

        [DllImport(LIBRARYNETSDK)]
        public static extern bool PLAY_SetDisplayCallBack(int nPort, fDisplayCBFun fDisplayCbFun, IntPtr nUser);
        [DllImport(LIBRARYNETSDK)]
        public static extern bool PLAY_SetVisibleDecCallBack(int nPort, fVisibleDecCBFun fVisibleDecCbFun, IntPtr nUser);

        [DllImport(LIBRARYNETSDK)]
        public static extern bool PLAY_SetVisibleDecodeCallBack(int nPort, fCBDecode fCbDecode, IntPtr nUser);

        [DllImport(LIBRARYNETSDK)]
        public static extern bool PLAY_SetDecCallBack(int nPort, fDecCBFun fDecCbFun);


        [DllImport(LIBRARYNETSDK)]
        public static extern bool PLAY_CatchPicEx(int nPort, string sFileName, int ePicfomat);

        [DllImport(LIBRARYNETSDK)]
        public static extern bool PLAY_SetPlaySpeed(int nPort, float fCoff);

        [DllImport(LIBRARYNETSDK)]
        public static extern long PLAY_GetPlayedTime(int nPort);

        [DllImport(LIBRARYNETSDK)]
        public static extern long PLAY_GetCurrentFrameRate(int nPort);

        //[DllImport(LIBRARYNETSDK)]
        //public static extern long PLAY_GetFileTime(int nPort);

        [DllImport(LIBRARYNETSDK)]
        public static extern long PLAY_GetPlayedTimeEx(int nPort);
        [DllImport(LIBRARYNETSDK)]
        public static extern long PLAY_SetPlayedTimeEx(int nPort, double time);
        [DllImport(LIBRARYNETSDK)]
        public static extern bool PLAY_SetPlayPos(int nPort, float pos);
        [DllImport(LIBRARYNETSDK)]
        public static extern float PLAY_GetPlayPos(int nPort);

        [DllImport(LIBRARYNETSDK)]
        public static extern bool PLAY_Pause(int nPort, bool nPause);

        [DllImport(LIBRARYNETSDK)]
        public static extern bool PLAY_AntiAliasEnable(int nPort, bool bEnable);

        [DllImport(LIBRARYNETSDK)]
        public static extern bool PLAY_SetPicQuality(int nPort, bool bHighQuality);

        [DllImport(LIBRARYNETSDK)]
        public static extern bool PLAY_QueryInfo(int nPort, int cmdType, IntPtr buf, int bufLen, ref int returnlen);

        [DllImport(LIBRARYNETSDK)]
        public static extern bool PLAY_SetDecCBStream(int nPort, int nStream);

        [DllImport(LIBRARYNETSDK)]
        public static extern int PLAY_GetLastErrorEx();

    }
}
