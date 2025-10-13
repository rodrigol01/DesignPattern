// See https://aka.ms/new-console-template for more information

using DesignPattern.Behavioral.Memento.Caretaker;
using DesignPattern.Behavioral.Memento.Object;

var documento = new Document("Proposta Comercial", "Versão inicial");
var history = new DocumentHistory();
history.SaveVersion(documento);
documento.Edit("Adicionadas condições de pagamento");
history.SaveVersion(documento);
documento.Edit("Incluída cláusula de confidencialidade");
Console.WriteLine("\n--- Desfazendo alterações ---");
history.RestoreVersion(documento);
history.RestoreVersion(documento);
history.RestoreVersion(documento);