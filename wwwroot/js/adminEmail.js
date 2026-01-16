var idEmail = "";
const emailConfigs = [
    { ID: 'c0aac1e4-908b-4d1b-911e-2e6d9509e8cb', Tipo: 'Cartera' },
    { ID: '7cdad5d3-4c05-4f63-a334-3a96ac089b62', Tipo: 'Comercial' },
    { ID: 'f4397074-9ed8-49ef-a701-45bfe0c7dd01', Tipo: 'BPM' },
    { ID: '0bce9a8b-a051-4f1d-96d1-49b51a9fc17f', Tipo: 'ServicioAlCliente' },
    { ID: '214a155b-7d6b-448d-a8e8-77098c52cc10', Tipo: 'Tramites' },
    { ID: '84a8b5d3-6757-469c-b5ad-96d0dffd82c7', Tipo: 'GestionDocumental' },
    { ID: '653d6cd7-1b45-4bbe-a9a8-f08e5b64cb2b', Tipo: 'Correspondencia' },
    { ID: 'faffed84-c830-4148-9c67-f46c6c551374', Tipo: 'CRM' }
];

$(document).ready(function () {
    kendo.culture("es-CO");
    $('[data-toggle="tooltip"]').tooltip({
        trigger: "hover"
    });
});

$("#winSelectEmail").kendoWindow({
    title: "Seleccionar proveedor de mail",
    visible: false,
    width: "650px",
    actions: ["close"],
    modal: true
}).data("kendoWindow");

$("#winEmailPrueba").kendoWindow({
    title: "Email de prueba",
    visible: false,
    width: "600px",
    actions: ["close"],
    modal: true
}).data("kendoWindow");

$("#txtDestinatario").kendoTextBox({
    label: {
        content: "Destinatario",
        floating: true
    }
});

$("#txtAsunto").kendoTextBox({
    label: {
        content: "Asunto",
        floating: true
    }
});

$("#txtBody").kendoTextBox({
    label: {
        content: "Cuerpo",
        floating: true
    }
});

$("#gvEmails").kendoGrid({
    dataSource: {
        //transport: {
        //    read: {
        //        url: "../Admin/GetMails",
        //        type: "GET",
        //        dataType: "json",
        //        contentType: "application/json; charset=utf-8"
        //    }
        //},
        data: emailConfigs,
        schema: {
            model: {
                id: "ID"
            }
        }
    },
    dataBound: function () {
        //var grid = $("#gvEmails").data("kendoGrid");
        //for (var i = 2; i < grid.columns.length; i++) {
        //    grid.autoFitColumn(i);
        //}
    },
    change: function (e) {
        //idMail = this.dataItem(this.select()).ID;
    },
    resizable: true,
    scrollable: true,
    selectable: "row",
    sortable: true,

    columns: [
        {
            template: '<button data-toggle="tooltip" class="btn btn-primary btn-xs" data-placement="right" title="Editar Cuenta" onclick="editarEmail()" ><i class="fas fa-pen"></i></button>',
            title: " ",
            width: 200,
            attributes: { class: "cnBotonGrid" }
        },
        {
            template: '<button data-toggle="tooltip" class="btn btn-success btn-xs" data-placement="right" title="Enviar un email de prueba" onclick="enviarPrueba()" ><i class="fas fa-envelope"></i></button>',
            title: " ",
            width: 200,
            attributes: { class: "cnBotonGrid" }
        },
        {
            field: "Tipo"
        }
    ]
});

function enviarPrueba() {
    $("#winEmailPrueba").data("kendoWindow").center().open();
}

async function isOutlookDomain(email) {
    const domain = email.split("@").pop().toLowerCase();
    const dnsApiUrl = `https://dns.google/resolve?name=${domain}&type=MX`;

    try {
        const response = await fetch(dnsApiUrl);
        const data = await response.json();
        console.log(data)

        if (data.Answer) {
            return data.Answer.some(record => record.data.includes("outlook"));
        }
    } catch (error) {
        console.error("Error al consultar DNS:", error);
    }

    return false;
}

$("#btnEnviarEmailPrueba").on("click", async function () {
    var to = $("#txtDestinatario").data("kendoTextBox").value();
    var subject = $("#txtAsunto").data("kendoTextBox").value();
    var body = $("#txtBody").data("kendoTextBox").value();

    const userResponse = await fetch("/email/getUserEmail");
    const userData = await userResponse.json();
    const email = userData.email.toLowerCase();

    let endpoint = null;

    if (email.includes("@gmail.com")) {
        endpoint = "/email/send";
    } else if (email.includes("@outlook.com") || email.includes("@hotmail.com") || await isOutlookDomain(email)) {
        endpoint = "/email/send-outlook";
    }

    const response = await fetch(endpoint, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ to, subject, body })
    });

    const result = await response.text();
    document.getElementById("email-status").innerText = result;
});

function editarEmail() {
    $("#winSelectEmail").data("kendoWindow").center().open();
}

$("#gmailLogin").on("click", async function () {
    window.location.href = "/auth/login";
});

$("#outlookLogin").on("click", async function () {
    window.location.href = "/auth/login-microsoft";
});

$("#logout").on("click", async function () {
    window.location.href = "/auth/logout";
});