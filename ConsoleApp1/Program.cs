using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.IO;
using System.Threading.Tasks;


namespace TaskManager
{
    class Program
    {

        static async Task Main(string[] args)
        {
            var gerenciador = new GerenciadorDeTarefas();
            await gerenciador.IniciarAsync();
        }
    }
}
