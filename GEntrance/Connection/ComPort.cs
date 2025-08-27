using log4net;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO.Ports;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using GEntrance.Utils;

namespace GEntrance.Connection
{
    public class ComPort
    {
        public SerialPort SerialPort { get; set; }

        private ComData lastData;

        public event EventHandler Received;

        public delegate void EventOnConnectComport(bool isConnect);

        public event EventOnConnectComport OnConnectComport;

        private static readonly ILog _log = Functions.GetLogger("ComPort");

        public bool IsConnect { get; set; }

        public ComPort()
        {
            Init();
        }

        public Task Init()
        {
            return Task.Run(() =>
            {
                try
                {

                    SerialPort?.Close();
                    SerialPort = null;
                    string[] ports = SerialPort.GetPortNames();
                    ASCIIEncoding encoder = new ASCIIEncoding();
                    foreach (string port in ports)
                    {
                        SerialPort serialPort = null;
                        serialPort = new SerialPort(port, 9600, Parity.None, 8, StopBits.One);
                        _log.Info($"[ScanPort] Start open serial port {port}");
                        if (serialPort is { IsOpen: false })
                        {
                            serialPort.Open();
                        }

                        if ((App.SerialPortVersion.Equals("3") || App.SerialPortVersion.Equals("2")) &&
                            App.SerialPortNo.Equals(port))
                        {
                            SerialPort = serialPort;
                            break;
                        }

                        else if (App.SerialPortVersion.Equals("1"))
                        {
                            byte[] arrayResponse = SendStringCommandAndGetResponse("barie_connect\n", serialPort,
                                "barie_connected\n".Length);
                            _log.Debug("Send command connect barrier");
                            var messageResponse = encoder.GetString(arrayResponse, 0, arrayResponse.Length);
                            _log.Debug("Ket qua khi ket noi port" + messageResponse);
                            if ("barier_connected\n".Equals(messageResponse))
                            {
                                SerialPort = serialPort;
                                break;
                            }
                        }

                        serialPort?.Close();
                    }
                    IsConnect = SerialPort != null;
                    OnConnectComport?.Invoke(isConnect: IsConnect);
                    if (SerialPort != null)
                    {
                       
                        SerialPort.WriteTimeout = 500;
                        SerialPort.ReadTimeout = 200;
                        this.SerialPort.DataReceived += new SerialDataReceivedEventHandler(DataReceivedHandler);
                    }
                }
                catch (Exception e)
                {
                    _log.Error("[ScanPort] ScanPort Exception", e);
                }
            });
        }

        private void DataReceivedHandler(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                SerialPort sp = (SerialPort)sender;
                ComData comData = new ComData();
                comData.message = sp.ReadExisting();
                comData.dateReceived = DateTime.Now;
                if (lastData == null || comData.dateReceived.Subtract(lastData.dateReceived).Seconds > App.BarrierOpenDuration)
                {
                    lastData = comData;
                    if (Received != null)
                        Received(comData, e);
                }
            }
            catch (Exception ex)
            {
                CloseAllRelay();
                _log.Info("[DataReceivedHandler]", ex);
            }
        }

        public static byte[] SendStringCommandAndGetResponse(String command, SerialPort serialPort, int lenResponse)
        {
            try
            {
                serialPort.WriteTimeout = 500;
                serialPort.ReadTimeout = 500;
                serialPort.Write(command);
                int count = lenResponse;
                var buffer = new byte[lenResponse];
                var offset = 0;
                while (count > 0)
                {
                    var readCount = serialPort.Read(buffer, offset, count);
                    offset += readCount;
                    count -= readCount;
                }
                return buffer;
            }
            catch(Exception e)
            {
                _log.Error("[SendStringCommandAndGetResponse]", e);
                return new byte[] { 0x00 };
            }
        }



        public byte[] SendCommand(byte[] command, SerialPort serialPort, int lenResponse)
        {
            serialPort.WriteTimeout = 500;
            serialPort.ReadTimeout = 500;
            serialPort.Write(command, 0, command.Length);
            int count = lenResponse;
            var buffer = new byte[lenResponse];
            var offset = 0;
            while (count > 0)
            {
                try
                {
                    if (serialPort.BytesToRead > 0)
                    {
                        var readCount = serialPort.Read(buffer, offset, count);
                        offset += readCount;
                        count -= readCount;
                        Trace.WriteLine("có data " + readCount);
                        _log.Info("có data " + readCount);
                        if (readCount != lenResponse)
                        {
                            return buffer;
                        }
                    }
                }
                catch (Exception te)
                {
                    CloseAllRelay();
                    _log.Info("Exception", te);
                    return new byte[] { 0x00 };
                }
            }
            return buffer;
        }

        public byte[] SendRemoteCommand(byte[] command, SerialPort serialPort, int lenResponse)
        {
            serialPort.WriteTimeout = 500;
            serialPort.ReadTimeout = 500;
            serialPort.Write(command, 0, command.Length);
            int count = lenResponse;
            var buffer = new byte[lenResponse];
            var offset = 0;
            while (count > 0)
            {
                try
                {
                    if (serialPort.BytesToRead > 0)
                    {
                        var readCount = serialPort.Read(buffer, offset, count);
                        offset += readCount;
                        count -= readCount;
                        _log.Info("có data " + readCount);
                        if (readCount != lenResponse)
                        {
                            return buffer;
                        }
                    }
                }
                catch (Exception te)
                {
                    CloseAllRelay();
                    _log.Info("Exception", te);
                    return new byte[] { 0x00 };
                }
            }
            return buffer;
        }
        public bool OpenBarrier()
        {
            byte[] cmdOpen = null;
            byte[] cmdReponse = null;
            if (App.SerialPortVersion.Equals("1"))
            {
                cmdOpen = new byte[] { 0x01, 0x05, 0x00, 0x00, 0xFF, 0x00, 0x8C, 0x3A, 0x0A };
                cmdReponse = new byte[] { 0x01, 0x05, 0x00, 0x00, 0xFF, 0x00, 0x8C, 0x3A, 0x0A };

            }
            else if (App.SerialPortVersion.Equals("2"))
            {
                cmdOpen = new byte[] { 0xFF, 0x05, 0x00, 0x00, 0xFF, 0x00, 0x99, 0xE4 };
                cmdReponse = new byte[] { 0xFF, 0x05, 0x00, 0x00, 0xFF, 0x00, 0x99, 0xE4 };
            }
            else if (App.SerialPortVersion.Equals("3"))
            {
                cmdOpen = new byte[] { 0x01, 0x05, 0x00, 0x00, 0xFF, 0x00, 0x8C, 0x3A };
                cmdReponse = new byte[] { 0x01, 0x05, 0x00, 0x00, 0xFF, 0x00, 0x8C, 0x3A };
            }
            try
            {
                byte[] arrayReponse = SendCommand(cmdOpen, SerialPort, cmdOpen.Length);
                _log.Info("[OpenBarrier] Ket qua khi open barrier by SendCommand" + BitConverter.ToString(arrayReponse));
                if (UnsafeCompare(cmdReponse, arrayReponse))
                {
                    _log.Info("[OpenBarrier] Open barrier thành công");
                    return true;
                }
                _log.Info("[OpenBarrier] Open barrier thất bại");
                return false;
            }
            catch (Exception ex)
            {
                CloseRelayOpenBarrier();
                _log.Error("[OpenBarrier]",ex);
            }
            return false;
        }

        public void CloseRelayOpenBarrier()
        {
            byte[] cmdOpen = null;
            byte[] cmdReponse = null;

            if (App.SerialPortVersion.Equals("2"))
            {
                cmdOpen = new byte[] { 0xFF, 0x05, 0x00, 0x00, 0x00, 0x00, 0xD8, 0x14 };
                cmdReponse = new byte[] { 0xFF, 0x05, 0x00, 0x00, 0x00, 0x00, 0xD8, 0x14 };
            }
            else if (App.SerialPortVersion.Equals("3"))
            {
                cmdOpen = new byte[] { 0x01, 0x05, 0x00, 0x00, 0x00, 0x00, 0xCD, 0xCA };
                cmdReponse = new byte[] { 0x01, 0x05, 0x00, 0x00, 0x00, 0x00, 0xCD, 0xCA };
            }

            try
            {
                byte[] arrayReponse = SendCommand(cmdOpen, SerialPort, cmdOpen.Length);
                _log.Info("Ket qua khi đóng relay 1 by SendCommand" + BitConverter.ToString(arrayReponse));
                if (UnsafeCompare(cmdReponse, arrayReponse))
                {
                    _log.Info("Đóng relay 1 thành công");
                }
                else
                {
                    _log.Info("Đóng relay 1 thất bại");
                }
            }
            catch (Exception ex)
            {
                CloseRelayOpenBarrier();
                _log.Error(ex.ToString());
            }
        }

        public bool CloseBarrier()
        {
            byte[] cmdOpen = null;
            byte[] cmdReponse = null;
            if (App.SerialPortVersion.Equals("1"))
            {
                cmdOpen = new byte[] { 0x01, 0x05, 0x00, 0x01, 0xFF, 0x00, 0xDD, 0xFA, 0x0A };
                cmdReponse = new byte[] { 0x01, 0x05, 0x00, 0x01, 0xFF, 0x00, 0xDD, 0xFA, 0x0A };

            }
            else if (App.SerialPortVersion.Equals("2"))
            {
                cmdOpen = new byte[] { 0xFF, 0x05, 0x00, 0x01, 0xFF, 0x00, 0xC8, 0x24 };
                cmdReponse = new byte[] { 0xFF, 0x05, 0x00, 0x01, 0xFF, 0x00, 0xC8, 0x24 };
            }
            else if (App.SerialPortVersion.Equals("3"))
            {
                cmdOpen = new byte[] { 0x01, 0x05, 0x00, 0x01, 0xFF, 0x00, 0xDD, 0xFA };
                cmdReponse = new byte[] { 0x01, 0x05, 0x00, 0x01, 0xFF, 0x00, 0xDD, 0xFA };
            }

            try
            {
                byte[] arrayReponse = SendCommand(cmdOpen, SerialPort, cmdOpen.Length);
                _log.Info("Ket qua khi close barrier by SendCommand" + BitConverter.ToString(arrayReponse));
                if (UnsafeCompare(cmdReponse, arrayReponse))
                {
                    _log.Info("Close barrier thành công");
                    return true;
                }
                else
                {
                    _log.Error("Close barrier thất bại");
                }
            }
            catch (Exception ex)
            {
                CloseRelayCloseBarrier();
                _log.Error("[CloseBarrier]",ex);
            }

            return false;
        }

        public void CloseRelayCloseBarrier()
        {
            byte[] cmdOpen = null;
            byte[] cmdReponse = null;

            if (App.SerialPortVersion.Equals("2"))
            {
                cmdOpen = new byte[] { 0xFF, 0x05, 0x00, 0x01, 0x00, 0x00, 0x89, 0xD4 };
                cmdReponse = new byte[] { 0xFF, 0x05, 0x00, 0x01, 0x00, 0x00, 0x89, 0xD4 };
            }
            else if (App.SerialPortVersion.Equals("3"))
            {
                cmdOpen = new byte[] { 0x01, 0x05, 0x00, 0x01, 0x00, 0x00, 0x9C, 0x0A };
                cmdReponse = new byte[] { 0x01, 0x05, 0x00, 0x01, 0x00, 0x00, 0x9C, 0x0A };
            }

            try
            {
                byte[] arrayReponse = SendCommand(cmdOpen, SerialPort, cmdOpen.Length);
                _log.Info("Ket qua khi đóng relay 2 by SendCommand" + BitConverter.ToString(arrayReponse));
                if (UnsafeCompare(cmdReponse, arrayReponse))
                {
                    _log.Info("Đóng relay 2 thành công");
                }
                else
                {
                    _log.Info("Đóng relay 2 thất bại");
                }
            }
            catch (Exception ex)
            {
                CloseRelayCloseBarrier();
                _log.Error("[CloseRelayCloseBarrier]", ex);
            }
        }

        public bool RemoteOpenBarrier(String version)
        {
            byte[] cmdOpen = null;
            byte[] cmdReponse = null;
            if (version.Equals("2"))
            {
                cmdOpen = new byte[] { 0xFF, 0x02, 0x00, 0x00, 0x00, 0x08, 0x6C, 0x12 };
            }
            else if (version.Equals("3"))
            {
                cmdOpen = new byte[] { 0x01, 0x02, 0x00, 0x00, 0x00, 0x08, 0x79, 0xCC };
            }
            byte[] cmdReponse1 = new byte[] { 0xFF, 0x02, 0x01, 0x02, 0x11, 0xA1 };
            byte[] cmdReponse2 = new byte[] { 0xFF, 0x02, 0x00, 0x00, 0x11, 0xA1 };
            byte[] cmdReponse3 = new byte[] { 0x01, 0x02, 0x01, 0x02, 0x20, 0x49 };
            try
            {
                byte[] arrayReponse = SendRemoteCommand(cmdOpen, SerialPort, cmdReponse1.Length);
                _log.Info("Ket qua khi remote barrier by SendCommand" + BitConverter.ToString(arrayReponse));
                if ((version.Equals("2") && (UnsafeCompare(cmdReponse1, arrayReponse) || UnsafeCompare(cmdReponse2, arrayReponse))) || (version.Equals("3") && UnsafeCompare(cmdReponse3, arrayReponse)))
                {
                    _log.Info("remote thành công");
                    return true;
                }
                _log.Info("remote thất bại");
                return false;
            }
            catch (Exception ex)
            {
                _log.Info(ex.ToString());
            }
            return false;
        }

        public void CloseAllRelay()
        {
            byte[] cmdOpen = null;
            byte[] cmdReponse = null;

            if (App.SerialPortVersion.Equals("2"))
            {
                cmdOpen = new byte[] { 0xFF, 0x0F, 0x00, 0x00, 0x00, 0x08, 0x01, 0x00, 0x70, 0x5D };
                cmdReponse = new byte[] { 0xFF, 0x05, 0x00, 0x01, 0x00, 0x00, 0x89, 0xD4 };
            }
            else if (App.SerialPortVersion.Equals("3"))
            {
                cmdOpen = new byte[] { 0x01, 0x0F, 0x00, 0x00, 0x00, 0x08, 0x01, 0x00, 0x0FE, 0x95 };
                cmdReponse = new byte[] { 0x01, 0x0F, 0x00, 0x00, 0x00, 0x08, 0x01, 0x00, 0x0FE, 0x95 };
            }

            try
            {
                byte[] arrayReponse = SendCommand(cmdOpen, SerialPort, cmdOpen.Length);
                _log.Info("Ket qua khi đóng toàn bộ relay by SendCommand" + BitConverter.ToString(arrayReponse));
                if (UnsafeCompare(cmdReponse, arrayReponse))
                {
                    _log.Info("Đóng toàn bộ relay thành công");
                }
                else
                {
                    _log.Info("Đóng toàn bộ relay thất bại");
                }
            }
            catch (Exception ex)
            {
                CloseRelayCloseBarrier();
                _log.Info(ex.ToString());
            }
        }

        public unsafe bool UnsafeCompare(byte[] a1, byte[] a2)
        {
            unchecked
            {
                if (a1 == a2) return true;
                if (a1 == null || a2 == null || a1.Length != a2.Length)
                    return false;
                fixed (byte* p1 = a1, p2 = a2)
                {
                    byte* x1 = p1, x2 = p2;
                    int l = a1.Length;
                    for (int i = 0; i < l / 8; i++, x1 += 8, x2 += 8)
                        if (*((long*)x1) != *((long*)x2)) return false;
                    if ((l & 4) != 0) { if (*((int*)x1) != *((int*)x2)) return false; x1 += 4; x2 += 4; }
                    if ((l & 2) != 0) { if (*((short*)x1) != *((short*)x2)) return false; x1 += 2; x2 += 2; }
                    if ((l & 1) != 0) if (*((byte*)x1) != *((byte*)x2)) return false;
                    return true;
                }
            }
        }
    }
    public class ComData
    {
        public String message { set; get; }
        public DateTime dateReceived { set; get; }
    }
}
