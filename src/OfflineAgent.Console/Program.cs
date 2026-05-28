using System;
using System.Threading;
using OfflineAgent.Core.Automation;

namespace OfflineAgent.ConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            // Thiết lập mã hóa UTF-8 để in tiếng Việt chuẩn trong console Windows
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            while (true)
            {
                Console.Clear();
                Console.WriteLine("==================================================================");
                Console.WriteLine("        OFFLINE C# AI AGENT RUNNER - CONTROL PANEL (NET 9.0)");
                Console.WriteLine("==================================================================");
                Console.WriteLine("1. Run FlaUI Windows Automation Test (Notepad Scenarios - No AI)");
                Console.WriteLine("2. Run YOLOv8 ONNX Object Detection (UI Elements - Comming Soon)");
                Console.WriteLine("3. Run Qwen2-VL ONNX Generative Vision Model (Comming Soon)");
                Console.WriteLine("4. Exit");
                Console.WriteLine("==================================================================");
                Console.Write("Enter your selection (1-4): ");

                var input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        ExecuteFlaUITest();
                        break;
                    case "2":
                        Console.WriteLine("\n[Vision] YOLOv8 ONNX module is under development. Press any key to return...");
                        Console.ReadKey();
                        break;
                    case "3":
                        Console.WriteLine("\n[GenAI] Qwen2-VL 2B ONNX module is under development. Press any key to return...");
                        Console.ReadKey();
                        break;
                    case "4":
                        Console.WriteLine("\nExiting Offline C# Agent. Goodbye!");
                        return;
                    default:
                        Console.WriteLine("\nInvalid selection. Press any key to try again...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        private static void ExecuteFlaUITest()
        {
            Console.Clear();
            Console.WriteLine("==================================================================");
            Console.WriteLine("   RUNNING FLAUI WINDOWS AUTOMATION TEST (NOTEPAD SCENARIOS)");
            Console.WriteLine("==================================================================");
            Console.WriteLine("[System] Step 1: Initializing FlaUI UIA3 Engine...");

            using (var helper = new WindowAutomationHelper())
            {
                try
                {
                    // Khởi chạy hoặc kết nối vào Notepad
                    Console.WriteLine("[System] Step 2: Starting or attaching to Notepad...");
                    var app = helper.StartOrAttach("notepad.exe");

                    // Chờ cửa sổ chính của Notepad xuất hiện
                    Console.WriteLine("[System] Step 3: Fetching main window handle...");
                    var window = helper.GetMainWindow(app);
                    Console.WriteLine($"[System] Success! Connected to Window: '{window.Title}'");

                    // Tự động viết văn bản vào Notepad ngầm dưới hệ thống
                    Console.WriteLine("[System] Step 4: Writing text into Notepad using native Windows API...");
                    string message = $"Hello from Offline C# Agent!\n" +
                                     $"This is an automated Windows OS control demo running 100% offline.\n" +
                                     $"No AI training required. Zero VRAM usage.\n" +
                                     $"Active time: {DateTime.Now:dd-MM-yyyy HH:mm:ss}";
                    
                    helper.WriteToNotepad(window, message);

                    Console.WriteLine("\n==================================================================");
                    Console.WriteLine("✅ TEST COMPLETED SUCCESSFULLY!");
                    Console.WriteLine("Notepad has been written to. You can check the Notepad window.");
                    Console.WriteLine("==================================================================");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n[Error] Test failed: {ex.Message}");
                }
            }

            Console.WriteLine("\nPress any key to return to Main Menu...");
            Console.ReadKey();
        }
    }
}
