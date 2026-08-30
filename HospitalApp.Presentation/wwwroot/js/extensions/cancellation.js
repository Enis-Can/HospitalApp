async function cancelPatientAppointment(appointmentId) {
    const token = document.querySelector('#antiForgeryForm input[name="__RequestVerificationToken"]').value;
    const res = await fetch('/Patient/Appointment/Cancel', {
        method: 'POST',
        headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
        body: `appointmentId=${appointmentId}&__RequestVerificationToken=${encodeURIComponent(token)}`
    });
    const data = await res.json();
    Swal.fire({
        icon: data.success ? 'success' : 'error',
        title: data.success ? 'İptal Edildi' : 'Hata',
        text: data.message
    }).then(() => { if (data.success) location.reload(); });
}

async function cancelDoctorAppointment(appointmentId) {
    const token = document.querySelector('#antiForgeryForm input[name="__RequestVerificationToken"]').value;
    const res = await fetch('/Doctor/Appointment/Cancel', {
        method: 'POST',
        headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
        body: `appointmentId=${appointmentId}&__RequestVerificationToken=${encodeURIComponent(token)}`
    });
    const data = await res.json();
    Swal.fire({
        icon: data.success ? 'success' : 'error',
        title: data.success ? 'İptal Edildi' : 'Hata',
        text: data.message
    }).then(() => { if (data.success) location.reload(); });
}