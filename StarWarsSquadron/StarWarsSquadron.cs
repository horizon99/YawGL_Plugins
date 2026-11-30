using StarWarsSquadron.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using YawGLAPI;
namespace StarWarsSquadron
{


    [Export(typeof(Game))]
    [ExportMetadata("Name", "Star Wars Squadrons")]
    [ExportMetadata("Version", "1.1")]
    class StarWarsSquadron : Game
    {
        [Serializable]
        public class DataFormat
        {
            // public IntPtr[] speed = { (IntPtr)0x0423A270, (IntPtr)0xA0, (IntPtr)0x48, (IntPtr)0x10, (IntPtr)0x230, (IntPtr)0x10, (IntPtr)0x58, (IntPtr)0x28C };
            // public IntPtr[] acceleration = { (IntPtr)0x042478B0, (IntPtr)0x18, (IntPtr)0x20, (IntPtr)0x0, (IntPtr)0x40 };
            // public IntPtr[] pitch = { (IntPtr)0x03E9FA18, (IntPtr)0x40, (IntPtr)0xC0, (IntPtr)0x88, (IntPtr)0x68, (IntPtr)0x3C0 };
            // public IntPtr[] roll = { (IntPtr)0x03E9FA18, (IntPtr)0x40, (IntPtr)0xC0, (IntPtr)0x88, (IntPtr)0x68, (IntPtr)0x3CC };
            // public IntPtr[] yaw = { (IntPtr)0x03E9FA18, (IntPtr)0x40, (IntPtr)0xC0, (IntPtr)0x88, (IntPtr)0x68, (IntPtr)0x3C4 };
            // public IntPtr[] speed = { (IntPtr)0x04AABFA8, (IntPtr)0x60, (IntPtr)0x80, (IntPtr)0x18, (IntPtr)0x4F8 };
            public IntPtr[] pitch = { (IntPtr)0x04AABFA8, (IntPtr)0x60, (IntPtr)0x80, (IntPtr)0x18, (IntPtr)0x4E8 };
            public IntPtr[] roll = { (IntPtr)0x04AABFA8, (IntPtr)0x60, (IntPtr)0x80, (IntPtr)0x18, (IntPtr)0x4F0 };
            public IntPtr[] yaw = { (IntPtr)0x04AABFA8, (IntPtr)0x60, (IntPtr)0x80, (IntPtr)0x18, (IntPtr)0x4EC };
            //     public IntPtr[] speed = { (IntPtr)0x04AABFA8, (IntPtr)0x60, (IntPtr)0x80, (IntPtr)0x18, (IntPtr)0x4F8 }
            //public IntPtr[] pitch = { (IntPtr)unchecked((long)0x1CFAACB10L) }; ; trop beau pour être vrai...
        }


        Thread readThread;
        public string PROCESS_NAME => "starwarssquadrons";
        public bool PATCH_AVAILABLE => true;
        public string AUTHOR => "YawVR/Fresh_CH";

        static Process handle;
        static IntPtr Base;
        private DataFormat data = new DataFormat();
        private IMainFormDispatcher dispatcher;
        private IProfileManager controller;
        private volatile bool running = false;
        public int STEAM_ID => 1222730;



        public string Description => Resources.description;

        public Stream Logo => GetStream("logo.png");
        public Stream SmallLogo => GetStream("recent.png");
        public Stream Background => GetStream("wide.png");



        [DllImport("kernel32.dll")]
        static extern uint GetLastError();

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool ReadProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress,
            [Out] byte[] buffer, UIntPtr size, out UIntPtr lpNumberOfBytesRead);

        public List<Profile_Component> DefaultProfile()
        {

            return new List<Profile_Component>() {
                new Profile_Component(0,0, 1f,1f,0f,false,true,-1,1f),
                new Profile_Component(1,1, 31.05f,31.05f,0f,false,false,-1,0.220000029f),
                new Profile_Component(2,2, 12.6f,12.6f,0f,false,true,-1,0.100000024f),

                new Profile_Component(3,1, 0.24f,0.24f,0f,false,true,-1,0.05f),



            };
        }
        public LedEffect DefaultLED()
        {

            return new LedEffect(

                EFFECT_TYPE.COLORCHANGE_LEFTRIGHT,
                2,
                new YawColor[] {
                    new YawColor(255, 255, 255),
                    new YawColor(80, 80, 80),
                    new YawColor(255, 255, 0),
                    new YawColor(0, 0, 255),
                },
                30f);
        }

        public void Exit()
        {
            running = false;
            // readThread.Abort();
        }

        public string[] GetInputData()
        {
            return new string[] {
                "Yaw","Pitch","Roll","Speed","YawSpeed"
            };
        }
        public void SetReferences(IProfileManager controller, IMainFormDispatcher dispatcher)
        {
            this.dispatcher = dispatcher;
            this.controller = controller;
        }

        public void Init()
        {
            data = new DataFormat(); // GetOffset returned null, which is bad, use the hard coded version
            readThread = new Thread(new ThreadStart(ReadFunction));
            readThread.Priority = ThreadPriority.Highest;
            running = true;
            readThread.Start();
        }
        private void ReadFunction()
        {

            try
            {
                float YawErtek = 0;
                float PitchCalc = 0;
                float RollCalc = 0;
                float YawCalc = 0;
                float Yaw = 0;
                float Speed = 0;
                float YawSpeed = 0;


                GetBase(PROCESS_NAME, null);
                while (running)
                {
                    try
                    {

                        float Pitch = readPtr(data.pitch, false);
                        float Roll = readPtr(data.roll, false);
                        float Yaw = readPtr(data.yaw, false);
                        //float Speed = readPtr(data.speed, false);
                        //float YawSpeed = Yaw;
                        //float Acceleration = readPtr(data.acceleration, false);
                        //float Pitch = readPtr(data.roll, false);
                        // PitchCalc = (Math.Abs(Pitch) < 5f) ? Pitch : PitchCalc;
                        // float Roll = GetRollValue(PROCESS_NAME, unchecked((long)0x1CFAACB10L)); trop beau pour être vrai...
                        RollCalc = (Math.Abs(Roll) < 5f) ? Roll : RollCalc;
                        YawCalc = (float)Math.Round((Math.Abs(Yaw) < 1f) ? Yaw : YawCalc, 1);
                        YawErtek += YawCalc;


                        //if (Math.Abs(PitchCalc) - Math.Abs(Pitch) > 0)
                        //{
                        //    PitchCalc = (float)(PitchCalc - 0.02f * Math.Sign(PitchCalc));
                        //}
                        //else
                        //{
                        //    PitchCalc = Pitch;
                        //}

                        // Pitch = Helpers.Lerp(PitchCalc,Pitch,0.008f);                   // PitchCalc = Pitch;

                        controller.SetInput(0, NormalizeAngle((float)YawErtek));

                        // if (PitchCalc != 0)
                        // {
                        controller.SetInput(1, PitchCalc);


                        if (RollCalc != 0)
                        {
                            controller.SetInput(2, RollCalc);
                        }

                        //controller.SetInput(3, ClampBetween(Acceleration, -100, 100));
                        controller.SetInput(3, Speed);

                        controller.SetInput(4, YawSpeed);

                        Thread.Sleep(20);
                    }

                    catch (Exception)
                    {
                        // If any error occurs during reading, just skip this frame and
                        // try again in the next one, this is to prevent the game from crashing
                        // if something goes wrong with reading the memory,
                        // like if the game is closed or if the offsets are wrong
                        ;
                    }
                }

            }
            catch (ThreadAbortException) { }
            catch (InvalidOperationException) { }


        }

        public void PatchGame()
        {
            string name = "Star Wars Squadrons";
            string installPath = dispatcher.GetInstallPath(name);
            Console.WriteLine(installPath);
        }

        private void GetBase(string processName, string module = null)
        {
            // First try to find the process by the normal name, if it fails try to find it
            // by the launcher name, if that fails then exit the game and show a message box
            try
            {
                Process[] p = Process.GetProcessesByName(processName);
                if (p.Length == 0)
                {
                    p = Process.GetProcessesByName(processName + "_launcher");
                    if (p.Length == 0)
                    {
                        dispatcher.DialogShow("Squadrons not running!", DIALOG_TYPE.INFO);
                        dispatcher.ExitGame();
                        return;
                    }
                }
                handle = p[0];

                Base = getBase(handle);
                //  Console.WriteLine("Original base: " + Base);
                if (module != null)
                {
                    Base = getBase(handle, module);
                }
            }
            catch (Win32Exception e)
            {
                Console.WriteLine(e);
                //dispatcher.ExitGame();
                return;
                //MessageBox.Show("Please switch game engine version to 64bit","Error", MessageBoxButtons.OK,MessageBoxIcon.Error,MessageBoxDefaultButton.Button3);
            }
        }
        static float readPtr(IntPtr[] offsets, bool debug = false)
        {
            try
            {
                IntPtr tmpptr = (IntPtr)0;

                for (int i = 0; i <= offsets.Length - 1; i++)
                {
                    if (i == 0)
                    {
                        if (debug)
                            Console.Write(Base.ToString("X") + "[Base] + " + offsets[i].ToString("X") + "[OFFSET 0]");
                        IntPtr ptr = IntPtr.Add(Base, (int)offsets[i]);
                        tmpptr = (IntPtr)ReadInt64(ptr, 8, handle.Handle);
                        if (debug)
                            Console.WriteLine(" is " + tmpptr.ToString("X"));
                        // Console.WriteLine(GetLastError());
                    }
                    else
                    {
                        if (debug)
                            Console.Write(tmpptr.ToString("X") + " + " + offsets[i].ToString("X") + "[OFFSET " + i + "]");
                        IntPtr ptr2 = IntPtr.Add(tmpptr, (int)offsets[i]);

                        if (i == offsets.Length - 1)
                        {
                            return (BitConverter.ToSingle(ReadBytes((IntPtr)handle.Handle, ptr2, 8), 0));
                        }
                        else
                        {
                            tmpptr = (IntPtr)ReadInt64(ptr2, 8, handle.Handle);
                        }
                        tmpptr = (IntPtr)ReadInt64(ptr2, 8, handle.Handle);
                        if (debug)
                            Console.WriteLine(" is " + tmpptr.ToString("X"));
                    }
                }

            }
            catch (IndexOutOfRangeException)
            {
            }
            catch (InvalidOperationException) { }
            catch (Win32Exception) { }
            return 0;
        }
        static IntPtr getBase(Process handle, string module = null)
        {
            try
            {
                ProcessModuleCollection modules = handle.Modules;
                if (module != null)
                {
                    for (int i = 0; i <= modules.Count - 1; i++)
                    {
                        if (modules[i].ModuleName == module)
                        {
                            return (IntPtr)modules[i].BaseAddress;
                        }
                    }
                    Console.WriteLine("Module Not Found");

                }
                else
                {

                    return (IntPtr)handle.MainModule.BaseAddress;
                }
                return (IntPtr)0;

            }
            catch (Win32Exception e)
            {
                Console.WriteLine(e);
                //dispatcher.ExitGame();
                return (IntPtr)null;
                //MessageBox.Show("Please switch game engine version to 64bit","Error", MessageBoxButtons.OK,MessageBoxIcon.Error,MessageBoxDefaultButton.Button3);
            }

        }

        public static byte[] ReadBytes(IntPtr Handle, IntPtr Address, uint BytesToRead)
        {
            try
            {
                UIntPtr ptrBytesRead;
                byte[] buffer = new byte[BytesToRead];
                bool ok = ReadProcessMemory(Handle, Address, buffer, (UIntPtr)BytesToRead, out ptrBytesRead);
                if (!ok) return null;
                return buffer;
            }
            catch (Win32Exception e)
            {
                Console.WriteLine(e);
                //dispatcher.ExitGame();
                return null;
                //MessageBox.Show("Please switch game engine version to 64bit","Error", MessageBoxButtons.OK,MessageBoxIcon.Error,MessageBoxDefaultButton.Button3);
            }
        }

        public static Int64 ReadInt64(IntPtr Address, uint length = 8, IntPtr? Handle = null)
        {
            try
            {
                IntPtr h = Handle ?? IntPtr.Zero;
                byte[] raw = ReadBytes(h, Address, length);
                if (raw == null) return 0L;
                return BitConverter.ToInt64(raw, 0);
            }
            catch (Win32Exception e)
            {
                Console.WriteLine(e);
                //dispatcher.ExitGame();
                return 0L;
                //MessageBox.Show("Please switch game engine version to 64bit","Error", MessageBoxButtons.OK,MessageBoxIcon.Error,MessageBoxDefaultButton.Button3);
            }
        }

        public static float ClampBetween(float v, float min, float max)
        {
            try
            {
                if (v < min) return min;
                if (v > max) return max;
                return v;
            }
            catch (Win32Exception e)
            {
                Console.WriteLine(e);
                //dispatcher.ExitGame();
                return 0;
                //MessageBox.Show("Please switch game engine version to 64bit","Error", MessageBoxButtons.OK,MessageBoxIcon.Error,MessageBoxDefaultButton.Button3);
            }
        }
        public static float NormalizeAngle(float angle)
        {
            try
            {
                float newAngle = angle;
                while (newAngle <= -180) newAngle += 360;
                while (newAngle > 180) newAngle -= 360;
                return newAngle;
            }
            catch (Win32Exception e)
            {
                Console.WriteLine(e);
                //dispatcher.ExitGame();
                return 0;
                //MessageBox.Show("Please switch game engine version to 64bit","Error", MessageBoxButtons.OK,MessageBoxIcon.Error,MessageBoxDefaultButton.Button3);
            }
        }

        public static float GetRollValue(string gameExeName, long relativeAddressOffset = 0x1CFAACB10L)
        {
            var processInstance = Process.GetProcessesByName(gameExeName).FirstOrDefault(p => !p.HasExited);

            if (processInstance == null || processInstance.HasExited) return 0;

            // Calculer adresse absolue dans processus cible : moduleBase + relativeAddressOffset
            long baseAddr = processInstance.MainModule.BaseAddress.ToInt64();
            long absAddr = baseAddr + relativeAddressOffset;
            IntPtr virtualPtr = new IntPtr(absAddr);

            byte[] buffer = new byte[4]; // float = 4 bytes
            UIntPtr bytesRead;

            bool success = ReadProcessMemory(
                processInstance.Handle,
                virtualPtr,
                buffer, (UIntPtr)buffer.Length, out bytesRead);

            if (!success || bytesRead == UIntPtr.Zero) return 0;

            try
            {
                float rollValue = BitConverter.ToSingle(buffer, 0);
                return rollValue;
            }
            catch (Exception ex)
            {
                //throw new InvalidOperationException("Erreur de conversion : " + ex.Message);
                return 0;
            }
        }
        public Dictionary<string, ParameterInfo[]> GetFeatures()
        {
            return null;
        }

        private Stream GetStream(string resourceName)
        {
            var assembly = GetType().Assembly;
            var rr = assembly.GetManifestResourceNames();
            string fullResourceName = $"{assembly.GetName().Name}.Resources.{resourceName}";
            return assembly.GetManifestResourceStream(fullResourceName);
        }

        public Type GetConfigBody()
        {
            return null;
        }
    }
}
