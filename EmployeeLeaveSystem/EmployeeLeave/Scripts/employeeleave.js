function toggleCalendar(calendarId) {
    var calendar = document.getElementById(calendarId);
    if (!calendar) {
        return;
    }

    if (calendar.style.display === 'none' || calendar.style.display === '') {
        calendar.style.display = 'block';
        calendar.scrollIntoView({ behavior: 'smooth', block: 'center' });
    } else {
        calendar.style.display = 'none';
    }
}

function printEmployee(hiddenFieldClientId, empNumberId, empNameId, birthDateId, qualificationId, leavesGridId) {
    var employeeIdField = document.getElementById(hiddenFieldClientId);
    if (!employeeIdField || !employeeIdField.value) {
        alert('Please select an employee to print.');
        return false;
    }

    var employeeNumber = document.getElementById(empNumberId).value;
    var employeeName = document.getElementById(empNameId).value;
    var birthDate = document.getElementById(birthDateId).value;
    var qualification = document.getElementById(qualificationId).options[document.getElementById(qualificationId).selectedIndex].text;
    var leavesTable = document.getElementById(leavesGridId);
    var leaveRows = '';

    if (leavesTable) {
        var rows = leavesTable.querySelectorAll('tbody tr');
        rows.forEach(function (row) {
            var cells = row.querySelectorAll('td');
            if (cells.length > 0) {
                leaveRows += '<tr>' +
                    '<td>' + cells[0].innerText + '</td>' +
                    '<td>' + cells[1].innerText + '</td>' +
                    '<td>' + cells[2].innerText + '</td>' +
                    '<td>' + cells[3].innerText + '</td>' +
                    '</tr>';
            }
        });
    }

    var printWindow = window.open('', '_blank');
    printWindow.document.write('<html><head><title>Employee Leave Report</title>');
    printWindow.document.write('<link rel="stylesheet" href="' + window.location.origin + '/Content/bootstrap.min.css" type="text/css" />');
    printWindow.document.write('<style>body{font-family:Arial,Helvetica,sans-serif;margin:40px;} table{width:100%;border-collapse:collapse;margin-top:20px;} th,td{padding:10px;border:1px solid #ccc;text-align:left;} h1,h2{margin-bottom:0.5rem;} .report-section{margin-bottom:1.5rem;}</style>');
    printWindow.document.write('</head><body>');
    printWindow.document.write('<h1>Employee Leave Report</h1>');
    printWindow.document.write('<div class="report-section"><h2>Employee Information</h2>');
    printWindow.document.write('<table><tr><th>Employee Number</th><td>' + employeeNumber + '</td></tr>');
    printWindow.document.write('<tr><th>Employee Name</th><td>' + employeeName + '</td></tr>');
    printWindow.document.write('<tr><th>Birth Date</th><td>' + birthDate + '</td></tr>');
    printWindow.document.write('<tr><th>Qualification</th><td>' + qualification + '</td></tr></table></div>');
    printWindow.document.write('<div class="report-section"><h2>Leave History</h2>');
    printWindow.document.write('<table><thead><tr><th>Leave Type</th><th>Start Date</th><th>Duration</th><th>End Date</th></tr></thead><tbody>' + leaveRows + '</tbody></table></div>');
    printWindow.document.write('</body></html>');
    printWindow.document.close();
    printWindow.focus();
    printWindow.print();
    printWindow.close();
    return false;
}
