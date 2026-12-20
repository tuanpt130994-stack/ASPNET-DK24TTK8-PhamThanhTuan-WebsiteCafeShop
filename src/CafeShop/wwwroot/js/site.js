const THOI_GIAN_THONG_BAO = 3000;
const khungThongBao = document.getElementById('thong-bao-khung');

function tuAnThongBao(thongBao) {
    setTimeout(() => thongBao.remove(), THOI_GIAN_THONG_BAO);
}

function hienThongBao(ma, loai, noiDung) {
    const thongBao = document.createElement('div');
    thongBao.className = `alert alert-${loai} thong-bao shadow-sm`;
    thongBao.setAttribute('role', 'alert');
    thongBao.dataset.ma = ma;
    thongBao.textContent = noiDung;
    khungThongBao.appendChild(thongBao);
    tuAnThongBao(thongBao);
}

khungThongBao.querySelectorAll('.thong-bao').forEach(tuAnThongBao);

let hangDoiThemGio = Promise.resolve();

document.addEventListener('submit', event => {
    const form = event.target;
    const cauHoi = event.submitter?.dataset.xacNhan ?? form.dataset.xacNhan;
    if (cauHoi && !window.confirm(cauHoi)) {
        event.preventDefault();
        return;
    }

    if (!form.matches('.form-them-gio')) return;
    event.preventDefault();

    const soLuong = form.elements.namedItem('soLuong');
    const loiSoLuong = form.querySelector('.loi-so-luong');
    if (loiSoLuong) loiSoLuong.textContent = '';
    if (!soLuong.checkValidity()) {
        if (loiSoLuong) loiSoLuong.textContent = 'Số lượng phải từ 1 đến 99.';
        soLuong.focus();
        return;
    }

    const nut = event.submitter ?? form.querySelector('button');
    nut.disabled = true;
    const duLieu = new URLSearchParams(new FormData(form));
    duLieu.delete('__RequestVerificationToken');

    hangDoiThemGio = hangDoiThemGio.then(async () => {
        try {
            const res = await fetch(form.action, {
                method: 'POST',
                headers: {
                    'RequestVerificationToken': document.querySelector('meta[name="csrf-token"]').content
                },
                body: duLieu
            });
            if (!res.ok) throw new Error();
            const ketQua = await res.json();
            hienThongBao(ketQua.ma, ketQua.loai, ketQua.noiDung);
            document.getElementById('gio-hang-so-luong').textContent = ketQua.soLuongGio;
        } catch {
            hienThongBao(khungThongBao.dataset.loiMangMa, 'danger', khungThongBao.dataset.loiMang);
        } finally {
            nut.disabled = false;
        }
    });
});
