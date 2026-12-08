function mascaraTelefone(valor) {
    var d = valor.replace(/\D/g, "").slice(0, 11);
    if (d.length > 10) return "(" + d.slice(0, 2) + ") " + d.slice(2, 7) + "-" + d.slice(7);
    if (d.length > 6)  return "(" + d.slice(0, 2) + ") " + d.slice(2, 6) + "-" + d.slice(6);
    if (d.length > 2)  return "(" + d.slice(0, 2) + ") " + d.slice(2);
    if (d.length > 0)  return "(" + d;
    return "";
}

function mascaraCep(valor) {
    var d = valor.replace(/\D/g, "").slice(0, 8);
    return d.length > 5 ? d.slice(0, 5) + "-" + d.slice(5) : d;
}

document.addEventListener("DOMContentLoaded", function () {
    document.querySelectorAll("[data-mask]").forEach(function (campo) {
        var aplicar = campo.dataset.mask === "telefone" ? mascaraTelefone : mascaraCep;
        campo.addEventListener("input", function () { campo.value = aplicar(campo.value); });
        campo.value = aplicar(campo.value);
    });
});
