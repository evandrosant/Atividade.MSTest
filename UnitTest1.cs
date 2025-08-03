namespace imc.mstest;

[TestClass]
public class UnitTest1
{
    [TestMethod]
    public void Teste_Calculo_IMC()
    {
        IMC i = new IMC
        {
            peso = 80,
            altura = 1.60

        };
        i.Calcular_IMC();
        Assert.AreEqual(31.25, i.imc);
    }

    [TestMethod]
    [DataRow(45, 1.70, "Abaixo do peso")]
    [DataRow(60, 1.70, "Peso normal")]
    [DataRow(75, 1.70, "Sobrepeso")]
    [DataRow(90, 1.70, "Obesidade de grau I")]
    [DataRow(105, 1.70, "Obesidade de grau II")]
    [DataRow(120, 1.70, "Obesidade de grau III")]
    public void Teste_Categorias_IMC(double peso, double altura, string categoriaEsperada)
    {
        IMC i = new IMC
        {
            peso = peso,
            altura = altura
        };

        i.Calcular_IMC();
        i.Classificar_IMC();

        Assert.AreEqual(categoriaEsperada, i.categoria);
    }

}