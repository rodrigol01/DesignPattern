// See https://aka.ms/new-console-template for more information

using DesignPattern.Builder.Builder;

//at this design pattern we can use the director class that padronize how de report should be constructed;
//at this example we wanna flexibility to build the report as we want, so I'll not use that.

//we can return in each method the constructor of builder itself as well, to link the build in one only one line
// eg: var obj = builder.DoIt(something here).DoIt(another stuff here).GetConcreteObject();

var pdfReportBuilder = new PdfReportBuilder();
pdfReportBuilder.BuildTitle("Report Title for PDF");
pdfReportBuilder.BuildContent("This is the content bro");
var pdfReport = pdfReportBuilder.GetReport();

Console.WriteLine(pdfReport);

var wordReportBuilder = new WordReportBuilder();
wordReportBuilder.BuildContent("This is the content bro");
wordReportBuilder.BuildFooter("Report Footer for Word");

var wordReport = wordReportBuilder.GetReport();

Console.WriteLine(wordReport);