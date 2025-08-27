using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing.Imaging;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using GBarrier.Utils;
using log4net;
using static System.Net.Mime.MediaTypeNames;

namespace GBarrier.Connection
{
    public class ComPort
    {
        private SerialPort serialPort;

        private ComData lastData;

        public event EventHandler Received;
        private static ILog Log = LogManager.GetLogger(typeof(ComPort));


        public ComPort(SerialPort serial)
        {
            this.serialPort = serial;
            serialPort.WriteTimeout = 500;
            serialPort.ReadTimeout = 200;
            this.serialPort.DataReceived += new SerialDataReceivedEventHandler(DataReceivedHandler);
        }

        private void DataReceivedHandler(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                SerialPort sp = (SerialPort)sender;
                ComData comData = new ComData();
                comData.message = sp.ReadExisting();
                comData.dateReceived = DateTime.Now;
                if (lastData == null || comData.dateReceived.Subtract(lastData.dateReceived).Seconds > Constants.BARRIER_OPEN_DURATION)
                {
                    lastData = comData;
                    if (Received != null)
                        Received(comData, e);
                }
            }
            catch(Exception ex)
            {
                CloseAllRelay();
                Log.Info(ex.ToString());
            }
        }

        public static SerialPort ScanPort()
        {
            string[] ports = SerialPort.GetPortNames();
            foreach (string port in ports)
            {
                Log.Info("Port" + ports);

            }
            ASCIIEncoding encoder = new ASCIIEncoding();
            foreach (string port in ports)
            {
                SerialPort serialPort = null;
                try
                {
                    serialPort = new SerialPort(port, 9600, Parity.None, 8, StopBits.One);
                    Log.Info("serialPort" + serialPort);
                    Log.Info("port" + port);

                }
                catch (IOException e)
                {
                    MessageBox.Show("IOException create serial port" + e);
                    Log.Info("IOException create serial port" + e);

                }
                catch (Exception e)
                {
                    MessageBox.Show("Exception create serial port" + e);
                    Log.Info("Exception create serial port" + e);


                }
                Log.Info("Start open serial port");
                if (!(serialPort.IsOpen))
                {
                    try
                    {
                        serialPort.Open();
                    }
                    catch (UnauthorizedAccessException e)
                    {
                        Log.Info("UnauthorizedAccessException open serial port" + e);

                    }
                    catch (ArgumentOutOfRangeException e)
                    {
                        Log.Info("ArgumentOutOfRangeException open serial port" + e);

                    }
                    catch (ArgumentException e)
                    {
                        Log.Info("ArgumentException open serial port" + e);

                    }
                    catch (IOException e)
                    {
                        Log.Info("IOException open serial port" + e);

                    }
                    catch (InvalidOperationException e)
                    {
                        Log.Info("InvalidOperationException open serial port" + e);
                    }
                    finally
                    {
                        Log.Info("finally");
                    }
                }
                Log.Info("Start open serial done");
                if ((Constants.VERSION.Equals("3") || Constants.VERSION.Equals("2")) && Constants.COM.Equals(port))
                    return serialPort;

                if(Constants.VERSION.Equals("1"))
                {
                    byte[] arrayReponse = SendStringCommandAndGetResponse("barie_connect\n", serialPort, "barie_connected\n".Length);
                    Log.Info("Send command connect barrier");
                    String messageResponse = encoder.GetString(arrayReponse, 0, arrayReponse.Length);
                    Log.Info("Ket qua khi ket noi port" + messageResponse);
                    if ("barie_connected\n".Equals(messageResponse))
                        return serialPort;
                }
                
                serialPort.Close();

            }
            return null;
        }
        public static byte[] SendStringCommandAndGetResponse(String command, SerialPort serialPort, int lenResponse){
            try {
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
                catch
                {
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
                        Log.Info("có data " + readCount);
                        if (readCount != lenResponse)
                        {
                            return buffer;
                        }
                    }
                }
                catch (Exception te)
                {
                    CloseAllRelay();
                    Log.Info("Exception", te);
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
                        Log.Info("có data " + readCount);
                        if (readCount != lenResponse)
                        {
                            return buffer;
                        }
                    }
                }
                catch (Exception te)
                {
                    CloseAllRelay();
                    Log.Info("Exception", te);
                    return new byte[] { 0x00 };
                }
            }
            return buffer;
        }
        public bool OpenBarrier()
        {
            MainWindow.Instance.status = false;
            byte[] cmdOpen = null;
            byte[] cmdReponse = null;
            if (Constants.VERSION.Equals("1"))
            {
                cmdOpen = new byte[] { 0x01, 0x05, 0x00, 0x00, 0xFF, 0x00, 0x8C, 0x3A, 0x0A };
                cmdReponse = new byte[] { 0x01, 0x05, 0x00, 0x00, 0xFF, 0x00, 0x8C, 0x3A, 0x0A };

            }
            else if(Constants.VERSION.Equals("2"))
            {
                cmdOpen = new byte[] { 0xFF, 0x05, 0x00, 0x00, 0xFF, 0x00, 0x99, 0xE4 };
                cmdReponse = new byte[] { 0xFF, 0x05, 0x00, 0x00, 0xFF, 0x00, 0x99, 0xE4 };
            }
            else if (Constants.VERSION.Equals("3"))
            {
                cmdOpen = new byte[] { 0x01, 0x05, 0x00, 0x00, 0xFF, 0x00, 0x8C, 0x3A };
                cmdReponse = new byte[] { 0x01, 0x05, 0x00, 0x00, 0xFF, 0x00, 0x8C, 0x3A };
            }
            try
            {
                byte[] arrayReponse = SendCommand(cmdOpen, serialPort, cmdOpen.Length);
                Log.Info("Ket qua khi open barrier by SendCommand" + BitConverter.ToString(arrayReponse));
                if (UnsafeCompare(cmdReponse, arrayReponse))
                {
                    Log.Info("Open barrier thành công");
                    return true;
                }
                Log.Info("Open barrier thất bại");
                return false;
            }
            catch (Exception ex)
            {
                CloseRelayOpenBarrier();
                Log.Info(ex.ToString());
            }
            return false;
        }

        public void CloseRelayOpenBarrier()
        {
            byte[] cmdOpen = null;
            byte[] cmdReponse = null;

            if (Constants.VERSION.Equals("2"))
            {
                cmdOpen = new byte[] { 0xFF, 0x05, 0x00, 0x00, 0x00, 0x00, 0xD8, 0x14 };
                cmdReponse = new byte[] { 0xFF, 0x05, 0x00, 0x00, 0x00, 0x00, 0xD8, 0x14 };
            }
            else if (Constants.VERSION.Equals("3"))
            {
                cmdOpen = new byte[] { 0x01, 0x05, 0x00, 0x00, 0x00, 0x00, 0xCD, 0xCA };
                cmdReponse = new byte[] { 0x01, 0x05, 0x00, 0x00, 0x00, 0x00, 0xCD, 0xCA };
            }

            try
            {
                byte[] arrayReponse = SendCommand(cmdOpen, serialPort, cmdOpen.Length);
                Log.Info("Ket qua khi đóng relay 1 by SendCommand" + BitConverter.ToString(arrayReponse));
                if (UnsafeCompare(cmdReponse, arrayReponse))
                {
                    Log.Info("Đóng relay 1 thành công");
                }
                else
                {
                    Log.Info("Đóng relay 1 thất bại");
                }
            }
            catch (Exception ex)
            {
                CloseRelayOpenBarrier();
                Log.Info(ex.ToString());
            }
        }

        public void CloseBarrier(SerialPort serialPort)
        {
            byte[] cmdOpen = null;
            byte[] cmdReponse = null;
            if (Constants.VERSION.Equals("1"))
            {
                cmdOpen = new byte[] { 0x01, 0x05, 0x00, 0x01, 0xFF, 0x00, 0xDD, 0xFA, 0x0A };
                cmdReponse = new byte[] { 0x01, 0x05, 0x00, 0x01, 0xFF, 0x00, 0xDD, 0xFA, 0x0A };

            }
            else if (Constants.VERSION.Equals("2"))
            {
                cmdOpen = new byte[] { 0xFF, 0x05, 0x00, 0x01, 0xFF, 0x00, 0xC8, 0x24 };
                cmdReponse = new byte[] { 0xFF, 0x05, 0x00, 0x01, 0xFF, 0x00, 0xC8, 0x24 };
            }
            else if (Constants.VERSION.Equals("3"))
            {
                cmdOpen = new byte[] { 0x01, 0x05, 0x00, 0x01, 0xFF, 0x00, 0xDD, 0xFA };
                cmdReponse = new byte[] { 0x01, 0x05, 0x00, 0x01, 0xFF, 0x00, 0xDD, 0xFA };
            }

            try
            {
                byte[] arrayReponse = SendCommand(cmdOpen, serialPort, cmdOpen.Length);
                Log.Info("Ket qua khi close barrier by SendCommand" + BitConverter.ToString(arrayReponse));
                if (UnsafeCompare(cmdReponse, arrayReponse))
                {
                    Log.Info("Close barrier thành công");
                }
                else
                {
                    Log.Info("Close barrier thất bại");
                }
            }
            catch (Exception ex)
            {
                CloseRelayCloseBarrier();
                Log.Info(ex.ToString());
            }
        }

        public void CloseRelayCloseBarrier()
        {
            byte[] cmdOpen = null;
            byte[] cmdReponse = null;

            if (Constants.VERSION.Equals("2"))
            {
                cmdOpen = new byte[] { 0xFF, 0x05, 0x00, 0x01, 0x00, 0x00, 0x89, 0xD4 };
                cmdReponse = new byte[] { 0xFF, 0x05, 0x00, 0x01, 0x00, 0x00, 0x89, 0xD4 };
            }
            else if (Constants.VERSION.Equals("3"))
            {
                cmdOpen = new byte[] { 0x01, 0x05, 0x00, 0x01, 0x00, 0x00, 0x9C, 0x0A };
                cmdReponse = new byte[] { 0x01, 0x05, 0x00, 0x01, 0x00, 0x00, 0x9C, 0x0A };
            }

            try
            {
                byte[] arrayReponse = SendCommand(cmdOpen, serialPort, cmdOpen.Length);
                Log.Info("Ket qua khi đóng relay 2 by SendCommand" + BitConverter.ToString(arrayReponse));
                if (UnsafeCompare(cmdReponse, arrayReponse))
                {
                    Log.Info("Đóng relay 2 thành công");
                }
                else
                {
                    Log.Info("Đóng relay 2 thất bại");
                }
            }
            catch (Exception ex)
            {
                CloseRelayCloseBarrier();
                Log.Info(ex.ToString());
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
                byte[] arrayReponse = SendRemoteCommand(cmdOpen, serialPort, cmdReponse1.Length);
                Log.Info("Ket qua khi remote barrier by SendCommand" + BitConverter.ToString(arrayReponse));
                if ((version.Equals("2") && (UnsafeCompare(cmdReponse1, arrayReponse) || UnsafeCompare(cmdReponse2, arrayReponse))) || (version.Equals("3") && UnsafeCompare(cmdReponse3, arrayReponse)))
                {
                    Log.Info("remote thành công");
                    return true;
                }
                 Log.Info("remote thất bại");
                 return false;
            }
            catch (Exception ex)
            {
                Log.Info(ex.ToString());
            }
            return false;
        }
        
        public void CloseAllRelay()
        {
            byte[] cmdOpen = null;
            byte[] cmdReponse = null;

            if (Constants.VERSION.Equals("2"))
            {
                cmdOpen = new byte[] { 0xFF, 0x0F, 0x00, 0x00, 0x00, 0x08, 0x01, 0x00, 0x70, 0x5D };
                cmdReponse = new byte[] { 0xFF, 0x05, 0x00, 0x01, 0x00, 0x00, 0x89, 0xD4 };
            }
            else if (Constants.VERSION.Equals("3"))
            {
                cmdOpen = new byte[] { 0x01, 0x0F, 0x00, 0x00, 0x00, 0x08, 0x01, 0x00, 0x0FE, 0x95 };
                cmdReponse = new byte[] { 0x01, 0x0F, 0x00, 0x00, 0x00, 0x08, 0x01, 0x00, 0x0FE, 0x95 };
            }

            try
            {
                byte[] arrayReponse = SendCommand(cmdOpen, serialPort, cmdOpen.Length);
                Log.Info("Ket qua khi đóng toàn bộ relay by SendCommand" + BitConverter.ToString(arrayReponse));
                if (UnsafeCompare(cmdReponse, arrayReponse))
                {
                    Log.Info("Đóng toàn bộ relay thành công");
                }
                else
                {
                    Log.Info("Đóng toàn bộ relay thất bại");
                }
            }
            catch (Exception ex)
            {
                CloseRelayCloseBarrier();
                Log.Info(ex.ToString());
            }
        }

        static unsafe bool UnsafeCompare(byte[] a1, byte[] a2)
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
