//Exemplo de factory totalmente genérica.

using DesignPattern.FactoryMethod;
using DesignPattern.FactoryMethod.Factories;
using DesignPattern.FactoryMethod.Objetos;

var genericFactory = new GenericDocumentoFactory();

var documentoPdf = genericFactory.Criar<PdfDocumento>();
Console.WriteLine("Solicitando impressão do documento PDF");
documentoPdf.Imprimir();
Console.WriteLine("Finalizado impressão do documento PDF");

var documentoWord = genericFactory.Criar<WordDocumento>();
Console.WriteLine("Solicitando impressão do documento Word"); 
documentoWord.Imprimir();
Console.WriteLine("Finalizado impressão do documento Word");

//Exemplo de factory genérica mas com registros dos objetos no seu construtor.

var factory = new DocumentoFactory();

Console.WriteLine("Solicitando impressão do documento PDF");
var documentoPdf2 = factory.Criar<PdfDocumento>();
Console.WriteLine("Finalizado impressão do documento PDF");

Console.WriteLine("Solicitando impressão do documento Word"); 
var documentoWord2 = factory.Criar<WordDocumento>();
Console.WriteLine("Finalizado impressão do documento Word");

//ainda é possível fazer factory com classes concretas de factory e não genérica
//viável quando são poucos variações de classes para instanciar.
//pode ser usado com template method e strategy pattern.