using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelloWorld;

public class OperacoesMatematicas
{
    public (int resultadoAdicao, string nome) Adicionar(int valor1, int valor2) {
        var resultado = valor1 + valor2;
        return (resultado, "Carlos");
    }
}
