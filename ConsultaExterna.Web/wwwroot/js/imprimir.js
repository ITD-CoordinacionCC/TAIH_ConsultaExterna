// CU-20: imprime la hoja de indicaciones. Va en un archivo porque la CSP no permite JavaScript en línea.
"use strict";

document.getElementById("imprimir")?.addEventListener("click", () => window.print());
