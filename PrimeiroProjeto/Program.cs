// Discografias

using Discografias.Services;
using Discografias.UI;

var bandaService = new BandaService();
var menu = new Menu(bandaService);

menu.ExibirMenu();