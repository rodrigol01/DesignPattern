using DesignPattern.Structural.Proxy.Proxy;

var relatorioAdmin = new RelatorioProxy("admin");
relatorioAdmin.Gerar();

Console.WriteLine();

var relatorioUser = new RelatorioProxy("joao");
relatorioUser.Gerar();

Console.ReadKey();