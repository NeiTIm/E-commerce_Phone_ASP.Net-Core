//const canvas = document.getElementById('wheel');
//const ctx = canvas.getContext('2d');
//const spinButton = document.getElementById('spinButton');
//const modal = document.getElementById('resultModal');
//const modalResultText = document.getElementById('modalResultText');
//const resultTextStatic = document.getElementById('resultTextStatic');
//const closeModal = document.getElementById('closeModal');
//const closeBtn = document.querySelector('.modal .close');
//const pointer = document.getElementById('pointer');

//const segments = [
//    // Đây là phần thông tin từ Model.SpinRewardsList mà bạn sẽ chèn qua Razor
//    // Bạn có thể lấy dữ liệu từ Model qua Razor để truyền vào mảng segments
//    // Ví dụ:
//    @foreach(var reward in Model.SpinRewardsList)
//{
//        string label = reward.RewardType switch
//        {
//        "point" => $"{reward.Value} Điểm",
//        "voucher" => "Voucher",
//        "ticket" => "Thêm Lượt",
//        "none" => "Chúc May Mắn",
//        _ => "Unknown"
//        };
//        @: { label: '@Html.Raw(HttpUtility.JavaScriptStringEncode(label))', type: '@reward.RewardType' },
//}
//];

//const colors = ['#FF6B6B', '#4ECDC4', '#45B7D1', '#96CEB4', '#FFEEAD', '#D4A5A5'];
//let spinning = false;
//let finalAngle = 0;

//function drawWheel() {
//    const centerX = canvas.width / 2;
//    const centerY = canvas.height / 2;
//    const radius = canvas.width / 2 - 10;
//    const arc = (2 * Math.PI) / segments.length;

//    ctx.clearRect(0, 0, canvas.width, canvas.height);
//    segments.forEach((segment, i) => {
//        ctx.beginPath();
//        ctx.fillStyle = colors[i % colors.length];
//        ctx.moveTo(centerX, centerY);
//        ctx.arc(centerX, centerY, radius, i * arc, (i + 1) * arc);
//        ctx.lineTo(centerX, centerY);
//        ctx.fill();
//        ctx.strokeStyle = '#fff';
//        ctx.lineWidth = 2;
//        ctx.stroke();

//        ctx.save();
//        ctx.translate(centerX, centerY);
//        ctx.rotate(i * arc + arc / 2);
//        ctx.fillStyle = '#fff';
//        ctx.font = 'bold 16px Poppins';
//        ctx.textAlign = 'center';
//        ctx.textBaseline = 'middle';

//        const textRadius = radius * 0.6;
//        let text = segment.label;
//        const maxLength = 10;
//        if (text.length > maxLength) text = text.substring(0, maxLength) + '...';

//        ctx.fillText(text, textRadius, 0);
//        ctx.restore();
//    });
//}

//function spinWheel(segmentIndex) {
//    if (spinning || segmentIndex >= segments.length) return;
//    spinning = true;
//    spinButton.disabled = true;

//    const arc = (2 * Math.PI) / segments.length;
//    const targetAngle = segmentIndex * arc + arc / 2;

//    let spinAngle = 0;
//    const spinDuration = 5000;
//    const startTime = Date.now();

//    function animate() {
//        const elapsed = Date.now() - startTime;
//        const progress = Math.min(elapsed / spinDuration, 1);
//        const easeOut = 1 - Math.pow(1 - progress, 4);
//        spinAngle = easeOut * (targetAngle + 6 * 2 * Math.PI);

//        ctx.clearRect(0, 0, canvas.width, canvas.height);
//        ctx.save();
//        ctx.translate(canvas.width / 2, canvas.height / 2);
//        ctx.rotate(-spinAngle); // Rotate in opposite direction for pointer alignment

//        ctx.translate(-canvas.width / 2, -canvas.height / 2);
//        drawWheel();
//        ctx.restore();

//        if (progress < 1) {
//            requestAnimationFrame(animate);
//        } else {
//            spinning = false;
//            spinButton.disabled = @Model.Tickets <= 0;
//            finalAngle = spinAngle % (2 * Math.PI); // Store final angle
//            alignPointer(segmentIndex);

//            const landedSegment = segments[segmentIndex % segments.length];
//            const resultText = landedSegment.type === 'none' ? 'Chúc bạn may mắn lần sau!' :
//                (landedSegment.type === 'point' ? `Bạn nhận được ${Model.SpinRewardsList[segmentIndex].Value} Điểm` :
//                    (landedSegment.type === 'voucher' ? `Bạn nhận được Voucher` :
//                        (landedSegment.type === 'ticket' ? 'Bạn nhận được 1 lượt quay miễn phí!' : 'Kết quả không xác định')));

//            // Cập nhật đồng thời cho cả 2 nơi hiển thị kết quả
//            modalResultText.textContent = resultText;
//            resultTextStatic.textContent = resultText;

//            modal.style.display = 'flex';
//        }
//    }

//    requestAnimationFrame(animate);
//}

//function alignPointer(segmentIndex) {
//    const arc = (2 * Math.PI) / segments.length;
//    const segmentAngle = segmentIndex * arc + arc / 2;
//    const rotation = (segmentAngle * 180 / Math.PI) - 90;
//    pointer.style.transform = `translate(-50%, -100%) rotate(${rotation}deg)`;
//}

//document.addEventListener('DOMContentLoaded', () => {
//    drawWheel();

//    closeModal.onclick = closeBtn.onclick = () => {
//        modal.style.display = 'none';
//    };

//    window.onclick = (event) => {
//        if (event.target === modal) {
//            modal.style.display = 'none';
//        }
//    };

//    @if (!string.IsNullOrEmpty(Model.RewardType) && Model.SegmentIndex >= 0) {
//        <text>spinWheel(@Model.SegmentIndex);</text>
//    }
//});
