# BÁO CÁO ĐỒ ÁN MÔN HỌC: TƯƠNG TÁC GIỮA CÁC ĐỐI TƯỢNG TRONG MÔI TRƯỜNG ẢO

**ĐỀ TÀI: LẬP TRÌNH GAME 3D LĂN BÓNG THU THẬP VẬT PHẨM (ROLL-A-BALL) SỬ DỤNG UNITY**

- **Họ và tên sinh viên:** Hà Viết Tài
- **Lớp:** TH29.17
- **Mã sinh viên (MSV):** 2924128058
- **Công cụ thực hiện:** Unity 6 Engine, C#, WebGL
- **Link triển khai thực tế:** [https://rollball.onrender.com/](https://rollball.onrender.com/)
- **Kho mã nguồn GitHub:** [https://github.com/baongocdev304/Roll-A-Ball-Game](https://github.com/baongocdev304/Roll-A-Ball-Game)

---

## MỤC LỤC
- **Chương 1: Mở đầu**
  - 1.1. Mục tiêu đề tài
  - 1.2. Nội dung báo cáo
- **Chương 2: Tổng quan về Engine Unity**
  - 2.1. Unity là gì?
  - 2.2. Sơ lược lịch sử hình thành và phát triển của Unity (2.2.1. Hình thành, 2.2.2. Giải thưởng, 2.2.3. Khách hàng)
  - 2.3. Tính năng của Engine Unity
  - 2.4. Các khái niệm cơ bản trong Unity (Asset, Scene, Game Object, Component, Script, Prefab, Material và Shader)
  - 2.5. Sơ nét về giao diện của Unity (Cửa sổ Scene và Hierarchy, Inspector, Cửa sổ Game, Cửa sổ Project)
  - 2.6. Chu kỳ sống của thành phần Script gắn trên đối tượng game
  - 2.7. Kết luận
- **Chương 3: Một số vấn đề và giải pháp khi xây dựng game với Engine Unity**
  - 3.1. Chuyển động của mô hình và các đối tượng trong game
  - 3.2. Tạo địa hình mặt sàn và tường giới hạn trong game
  - 3.3. Chiếu sáng cảnh vật trong môi trường 3D
  - 3.4. Đặt mô hình lên địa hình và xử lý tương tác va chạm vật lý
  - 3.5. Xử lý di chuyển trong bản đồ (Bàn phím máy tính và Cần gạt cảm ứng trên điện thoại)
  - 3.6. Xây dựng giao diện người dùng (UI Canvas) và điều khiển góc nhìn Camera
- **Chương 4: Ứng dụng game phát triển trên Unity**
  - 4.1. Giới thiệu game
  - 4.2. Các quy luật chơi chính (Di chuyển, Thu thập vật phẩm và trang bị Khiên bảo vệ, Tấn công và Phòng thủ, Điều kiện Thắng – Thua)
  - 4.3. Phân tích và thiết kế các đối tượng tương tác trong môi trường ảo
  - 4.4. Chi tiết mã nguồn C# triển khai các thành phần trong game
- **Chương 5: Kết luận và hướng phát triển**
  - 5.1. Các kết quả đạt được (Về mặt lý thuyết và công nghệ, Ứng dụng game)
  - 5.2. Hướng phát triển
- **Danh mục tài liệu tham khảo**

---

## Chương 1: MỞ ĐẦU

### 1.1. Mục tiêu đề tài
Tương tác giữa các đối tượng trong môi trường ảo là một lĩnh vực công nghệ quan trọng và đang phát triển mạnh mẽ trong công nghiệp phần mềm, mô phỏng thực tế ảo cũng như phát triển trò chơi điện tử. Đề tài này thuộc hướng tìm hiểu công nghệ mô phỏng không gian ba chiều (3D), từ đó thiết kế và xây dựng một ứng dụng thực tiễn hoàn chỉnh. Mục tiêu của đề tài là tìm hiểu chuyên sâu về kiến trúc của Engine Unity và sử dụng Unity để xây dựng thử nghiệm trò chơi 3D tương tác vật lý thời gian thực có tên **“Lăn bóng thu thập vật phẩm (Roll-A-Ball)”** hỗ trợ chơi trên cả máy tính và trình duyệt Web trên điện thoại di động.

Để thực hiện được điều này, nội dung nghiên cứu và thực hiện của đồ án bao gồm:
- Tìm hiểu tổng quan về kiến trúc của Engine Unity và phương pháp tạo lập, quản lý các đối tượng 3D (`GameObject`) trong môi trường ảo.
- Tìm hiểu các vấn đề kỹ thuật cốt lõi như: khởi tạo mô hình 3D và Prefab, gắn vật liệu (`Material` & `Shader`), làm đối tượng chuyển động bằng lực vật lý (`Rigidbody`) và phép biến đổi hình học (`Transform`), cách tạo địa hình mặt sàn và tường giới hạn, thiết lập nguồn chiếu sáng, xử lý tương tác va chạm cứng (`Collision`) và va chạm vùng cảm biến (`Trigger`), điều khiển góc nhìn Camera và xây dựng giao diện điều khiển cảm ứng đa nền tảng.
- Xây dựng, kiểm thử và triển khai hoàn chỉnh ứng dụng game 3D **Roll-A-Ball** bằng Unity kết hợp ngôn ngữ lập trình C# và xuất bản lên môi trường Web/Mobile.

### 1.2. Nội dung báo cáo
Báo cáo đồ án bao gồm 5 chương:
- **Chương 1 – Mở đầu:** Trình bày mục tiêu đề tài, phạm vi nghiên cứu và cấu trúc tổng thể của báo cáo.
- **Chương 2 – Tổng quan về Engine Unity:** Giới thiệu tổng quan về Unity, lịch sử hình thành và phát triển, trình bày các khái niệm cơ bản (`Asset`, `Scene`, `GameObject`, `Component`, `Script`, `Prefab`, `Material`, `Shader`), các tính năng nổi bật, giao diện làm việc và đặc biệt là chu kỳ sống của thành phần Script gắn trên đối tượng game.
- **Chương 3 – Một số vấn đề và giải pháp khi xây dựng game với Engine Unity:** Trình bày các bài toán kỹ thuật gặp phải trong quá trình xây dựng môi trường tương tác 3D trên Unity và đưa ra giải pháp xử lý kèm mã nguồn minh họa cụ thể.
- **Chương 4 – Ứng dụng game phát triển trên Unity:** Trình bày cốt truyện giới thiệu game, các quy luật chơi chính (Di chuyển, Thu thập vật phẩm, Khiên bảo vệ, Tấn công/Phòng thủ), bảng thiết kế tương tác đối tượng và chi tiết kiến trúc mã nguồn C# của game **3D Roll-A-Ball**.
- **Chương 5 – Kết luận và hướng phát triển:** Tổng kết các kết quả đạt được của đồ án và đề xuất các hướng mở rộng, nâng cấp ứng dụng trong tương lai.

---

## Chương 2: TỔNG QUAN VỀ ENGINE UNITY

Nội dung chương này giới thiệu về Engine Unity và nêu lên các khái niệm cơ bản trong Unity; đặc biệt trong chương này còn trình bày kiến trúc tổng quan của Unity và vòng đời hoạt động của các kịch bản điều khiển (`Script`) mà em đã xác định được từ những thành phần mà Unity cung cấp.

### 2.1. Unity là gì?
Đã qua rồi thời kỳ làm game trên nền Flash căn bản và buồn chán với những chuyển động thật cứng nhắc. Unity mang lại sức mạnh kỳ diệu cho nhân vật và các đối tượng mà chúng ta muốn thể hiện sống động hơn trong không gian 3 chiều đầy huyền ảo. Công nghệ cao này tạo ra một bước đột phá mới về sự khác biệt trong công nghệ làm game hiện nay, mang đến cho người chơi một cảm giác rất khác lạ và hào hứng trong từng chuyển động.

Unity 3D được dùng để làm video game, hoặc những nội dung có tính tương tác như thể hiện kiến trúc, mô phỏng vật lý, thực tế ảo (VR/AR) và hoạt hình thời gian thực. Unity là một trong những engine được giới làm game chuyên nghiệp lẫn sinh viên cực kỳ ưa chuộng bởi khả năng tuyệt vời của nó là phát triển trò chơi đa nền tảng. Trình biên tập (Unity Editor) chạy trên Windows, macOS và Linux, và có thể xuất ra game cho Windows, Mac, Linux, iOS, Android, WebGL (chạy trực tiếp trên trình duyệt Chrome, Safari, Firefox, Edge mà không cần cài đặt plugin), cũng như các hệ máy Console.

- **Sức mạnh:** Unity có thể tạo ra được nhiều loại game 2D và 3D đa dạng, dễ sử dụng với người mới bắt đầu nhưng vẫn đạt chất lượng đồ họa và vật lý cao, chạy hầu hết trên các hệ điều hành và thiết bị di động.
- **Sự tiện lợi:** Trong Unity chúng ta có thể import trực tiếp các file mô hình từ 3ds Max, Maya, Blender, Cinema4D hoặc tạo trực tiếp các khối hình học 3D ngay trong Editor. Việc đặt các thuộc tính vật lý (trọng lực, khối lượng, ma sát, vùng va chạm) trong Unity cũng cực kỳ dễ dàng và hỗ trợ sẵn nhiều chức năng.

### 2.2. Sơ lược lịch sử hình thành và phát triển của Unity
- **2.2.1. Hình thành:** Phần lõi của Unity ban đầu được viết bởi Joachim Ante vào năm 2001. Công ty được hình thành vào năm 2005 và bắt đầu với phiên bản 1.0. Đến năm 2007, Unity nâng lên phiên bản 2.0. Unity bắt đầu hỗ trợ iPhone vào năm 2008 và chính thức hỗ trợ Android vào năm 2010 với phiên bản 3.0. Tiếp nối sự phát triển đó, các phiên bản Unity 4, Unity 5, chuỗi Unity 2017–2022 LTS và hiện nay là **Unity 6** đã đưa Unity trở thành công cụ phát triển môi trường 3D thời gian thực phổ biến nhất thế giới.
- **2.2.2. Giải thưởng:** Năm 2006 đạt giải *"Best Use of Mac OS X Graphics"* tại Apple's WWDC; năm 2009 có tên trong *"Top 5 công ty game của năm"* do Gamasutra tổ chức; năm 2010 đoạt giải *Best Engine Finalist* do Develop Magazine bình chọn và giải *Technology Innovation Award* của Wall Street Journal.
- **2.2.3. Khách hàng:** Được hàng triệu người đăng ký sử dụng gồm Bigpoint, Cartoon Network, Coca-Cola, Disney, Electronic Arts, LEGO, Microsoft, NASA, Ubisoft, Warner Bros, các chuyên gia độc lập và sinh viên.

### 2.3. Tính năng của Engine Unity
- Môi trường phát triển tích hợp với tính năng kế thừa, khả năng chỉnh sửa đồ họa trực quan, chức năng kiểm tra chi tiết (`Inspector`), và đặc biệt là tính năng xem trước game ngay trong lúc xây dựng (**Live Game Preview**).
- Triển khai đa nền tảng: Windows, macOS, Linux, Web (WebGL / HTML5), iOS, Android, Nintendo Switch, Xbox, PlayStation.
- Tài nguyên (model, âm thanh, hình ảnh, kịch bản C#...) được tải vào trong Unity và tự động cập nhật ngay nếu tài nguyên có sự thay đổi.
- Graphics Engine sử dụng Direct3D (Windows), Metal (macOS, iOS), OpenGL, Vulkan (Android, Linux) và WebGL 2.0 (Web).

### 2.4. Các khái niệm cơ bản trong Unity
- **2.4.1. Asset:** Mọi thành phần nguyên liệu tạo nên trò chơi (Script C#, Material, Texture, Model 3D, Audio, Prefab) lưu trong thư mục `Assets/`.
- **2.4.2. Scene:** Màn chơi hoặc không gian 3D chứa các đối tượng của trò chơi (ví dụ `SampleScene`).
- **2.4.3. Game Object:** Thực thể cơ bản nhất hiện diện trong Scene (Quả cầu `Player`, Mặt sàn `Ground`, Bức tường `Wall`, Khối tinh thể `Crystal_Pickup`, Chướng ngại vật `Obstacle`, `Main Camera`, `Directional Light`).
- **2.4.4. Component:** Các khối chức năng gắn vào GameObject để định nghĩa thuộc tính và hành vi (`Transform`, `Mesh Filter`, `Mesh Renderer`, `Rigidbody`, `SphereCollider`, `BoxCollider`).
- **2.4.5. Script:** Tệp mã nguồn C# kế thừa từ `MonoBehaviour` gắn vào GameObject để lập trình quy luật di chuyển, va chạm, cộng điểm và thắng/thua.
- **2.4.6. Prefab:** Khuôn mẫu đối tượng đã cấu hình hoàn chỉnh để nhân bản ra nhiều đối tượng giống nhau (10 tinh thể năng lượng, 4 chướng ngại vật).
- **2.4.7. Material và Shader:** `Material` quy định tính chất quang học bề mặt (màu sắc, độ bóng); `Shader` là chương trình tính toán hiệu ứng ánh sáng trên bề mặt đó (`Universal Render Pipeline/Lit` hoặc `Standard`).

### 2.5. Sơ nét về giao diện của Unity
- **2.5.1. Cửa sổ Scene và Hierarchy:** `Hierarchy` hiển thị danh sách GameObject trong Scene theo cấu trúc cây cha – con; `Scene` là không gian đồ họa 3D trung tâm để bố trí các đối tượng.
- **2.5.2. Inspector:** Liệt kê toàn bộ các Component và biến `public` của đối tượng đang được chọn để tinh chỉnh trực tiếp.
- **2.5.3. Cửa sổ Game:** Mô phỏng chính xác màn hình trải nghiệm thực tế của người chơi qua ống kính `Main Camera` khi nhấn nút **Play (▶)**.
- **2.5.4. Cửa sổ Project:** Hiển thị toàn bộ cấu trúc tệp tin trong thư mục `Assets/` của dự án kèm cửa sổ `Console` báo trạng thái.

### 2.6. Chu kỳ sống của thành phần Script gắn trên đối tượng game
1. `Awake()`: Gọi đầu tiên khi Script được nạp (thiết lập Singleton `GameManager.Instance`).
2. `OnEnable()`: Gọi khi đối tượng được kích hoạt.
3. `Start()`: Gọi một lần duy nhất trước hàm `Update()` đầu tiên (`rb = GetComponent<Rigidbody>()`).
4. `FixedUpdate()`: Gọi theo chu kỳ vật lý cố định (`0.02s`), dùng để tác động lực đẩy vật lý `rb.AddForce()`.
5. `OnTriggerEnter()` & `OnCollisionEnter()`: Tự động gọi khi xảy ra tương tác va chạm giữa các `Collider`.
6. `Update()`: Gọi mỗi khung hình hiển thị để đọc tín hiệu bàn phím/cảm ứng, xoay tinh thể và di chuyển chướng ngại vật.
7. `LateUpdate()`: Gọi cuối mỗi khung hình để cập nhật vị trí `Main Camera` bám theo quả cầu.
8. `OnDisable()` & `OnDestroy()`: Gọi khi đối tượng bị ẩn hoặc bị hủy.

### 2.7. Kết luận
Trong chương này chúng ta đã tìm hiểu tổng quan về Engine Unity, nắm rõ các khái niệm cơ bản cũng như chu kỳ sống của thành phần Script gắn trên đối tượng game. Chương tiếp theo ta sẽ đi sâu vào các vấn đề kỹ thuật và giải pháp cụ thể khi lập trình tương tác giữa các đối tượng 3D trên Unity.

---

## Chương 3: MỘT SỐ VẤN ĐỀ VÀ GIẢI PHÁP KHI XÂY DỰNG GAME VỚI ENGINE UNITY

Trong môi trường không gian 3 chiều (3D), mỗi mô hình đối tượng được cấu tạo từ một lưới đa giác (`Mesh`) kết hợp với vật liệu bề mặt (`Material`), thành phần va chạm (`Collider`) và kịch bản điều khiển (`Script`). Khi xây dựng trò chơi 3D **Roll-A-Ball**, chúng ta khởi tạo các đối tượng từ các khối 3D cơ bản của Unity (`Sphere`, `Cube`) và gắn vật liệu (`Material`) vào thành phần `Renderer`:

```csharp
private static Material CreateOrLoadMaterial(string matName, Color color)
{
    Shader shader = Shader.Find("Universal Render Pipeline/Lit");
    if (shader == null) shader = Shader.Find("Standard");
    Material mat = new Material(shader);
    mat.color = color;
    if (mat.HasProperty("_BaseColor"))
    {
        mat.SetColor("_BaseColor", color);
    }
    return mat;
}
```

### 3.1. Chuyển động của mô hình và các đối tượng trong game
- **Vấn đề:** Sau khi đã đưa các đối tượng 3D vào trong màn chơi (gồm Quả cầu nhân vật chính, 10 Khối tinh thể năng lượng, 2 Vật phẩm Khiên bảo vệ và 4 Chướng ngại vật), làm thế nào để mỗi loại đối tượng có quy luật chuyển động riêng biệt, tự nhiên và sinh động trong không gian 3D?
- **Giải pháp:**
  1. **Chuyển động tự xoay tròn 3 trục tại chỗ (Tinh thể năng lượng & Khiên bảo vệ):** Sử dụng hàm `transform.Rotate(rotationSpeed * Time.deltaTime)` trong `Update()`.
  2. **Chuyển động tuần tra qua lại giữa 2 điểm A – B (Chướng ngại vật):** Sử dụng hàm `Vector3.MoveTowards(transform.position, targetPoint, speed * Time.deltaTime)` trong `Update()` và đảo chiều khi chạm đích.
  3. **Chuyển động lăn có quán tính vật lý (Quả cầu Player):** Gắn `Rigidbody` và tác động lực đẩy `rb.AddForce(movement * moveSpeed)` trong `FixedUpdate()`.
- **Kết luận:** Kết hợp phép biến đổi hình học (`Rotate`, `MoveTowards`) và lực vật lý (`Rigidbody.AddForce`) giúp cảnh game chuyển động mượt mà và tối ưu hiệu năng.

### 3.2. Tạo địa hình mặt sàn và tường giới hạn trong game
- **Vấn đề:** Địa hình là thành phần nâng đỡ các vật thể. Nếu không có collider và tường bao quanh, quả cầu chịu tác động của trọng lực sẽ rơi xuống vực hoặc văng khỏi khu vực chơi.
- **Giải pháp:** Thiết kế mặt sàn `Ground` bằng khối hộp phẳng `(22, 1, 22)` đặt tại `(0, -0.5, 0)` và 4 bức tường chắn (`Wall_North`, `Wall_South`, `Wall_East`, `Wall_West`) gắn `BoxCollider` tĩnh bao quanh 4 mép sàn.
- **Kết luận:** Đảm bảo phát hiện va chạm chính xác tuyệt đối và đạt tốc độ 60 FPS ổn định trên cả điện thoại di động.

### 3.3. Chiếu sáng cảnh vật trong môi trường 3D
- **Vấn đề:** Cảnh vật và các khối 3D nếu thiếu ánh sáng định hướng sẽ không có độ nổi khối và bóng đổ.
- **Giải pháp:** Sử dụng `Directional Light` chiếu nghiêng từ trên cao xuống kết hợp `Ambient Light` và bật `Cast Shadows`.
- **Kết luận:** Chiếu sáng làm cho mặt sàn, các khối tinh thể xoay tròn và quả cầu trông nổi khối, có chiều sâu không gian 3D rõ nét.

### 3.4. Đặt mô hình lên địa hình và xử lý tương tác va chạm vật lý
- **Vấn đề:** Cần phân biệt tương tác đi xuyên qua để nhặt vật phẩm (Tinh thể, Khiên) với tương tác va chạm cứng (Chướng ngại vật, Tường).
- **Giải pháp:**
  - Dùng `Is Trigger = true` và `OnTriggerEnter(Collider other)` cho Tinh thể năng lượng (+10 điểm) và Khiên bảo vệ (bật Khiên 5 giây).
  - Dùng `Is Trigger = false` và `OnCollisionEnter(Collision collision)` cho Chướng ngại vật tuần tra (nếu đang có Khiên thì phá hủy chướng ngại vật; nếu không có Khiên thì đưa bóng về điểm xuất phát và trừ 1 mạng).
- **Kết luận:** Phân tách `OnTriggerEnter` và `OnCollisionEnter` giúp xử lý chính xác mọi tương tác vật lý trong môi trường ảo.

### 3.5. Xử lý di chuyển trong bản đồ (Bàn phím máy tính và Cần gạt cảm ứng trên điện thoại)
- **Vấn đề:** Điện thoại di động không có bàn phím vật lý `WASD` như máy tính.
- **Giải pháp:** Xây dựng lớp `VirtualJoystick.cs` kế thừa `IDragHandler`, `IPointerDownHandler`, `IPointerUpHandler` để tạo cần gạt cảm ứng ngay trên màn hình, kết hợp đọc tín hiệu bàn phím trong `PlayerController.cs`.
- **Kết luận:** Trò chơi vận hành thuận tiện trên cả máy tính và trình duyệt điện thoại.

### 3.6. Xây dựng giao diện người dùng (UI Canvas) và điều khiển góc nhìn Camera
- **Vấn đề:** Nếu đặt `Main Camera` làm con trực tiếp của quả cầu `Player`, Camera sẽ bị xoay lộn vòng khi bóng lăn.
- **Giải pháp:** Tách rời `Main Camera` và cập nhật vị trí `transform.position = target.position + offset` trong hàm `LateUpdate()`. Sử dụng `Canvas (ScaleWithScreenSize)` để hiển thị Điểm số, Mạng sống, Trạng thái Khiên và màn hình Thắng/Thua.
- **Kết luận:** Giúp góc nhìn luôn ổn định và hiển thị đầy đủ thông tin trạng thái trò chơi.

---

## Chương 4: ỨNG DỤNG GAME PHÁT TRIỂN TRÊN UNITY

### 4.1. Giới thiệu game
Một vùng đất không gian ba chiều (3D) từng tràn đầy năng lượng và cân bằng trong nhiều thế kỷ. Một ngày nọ, sự cố hỗn loạn không gian xuất hiện khiến nguồn năng lượng trung tâm bị phân tách thành 10 khối tinh thể năng lượng văng ra khắp đấu trường nổi, đồng thời kích hoạt các khối chướng ngại vật cơ học màu đỏ tuần tra liên tục để ngăn chặn bất kỳ ai tiếp cận. Và lần này, người chơi sẽ hóa thân thành **Quả cầu Năng lượng (Energy Ball)** đối mặt với các chướng ngại vật để thu hồi toàn bộ tinh thể. *“Tôi nghĩ bạn sẽ thích câu chuyện và thử thách làm chủ quán tính này!”*

### 4.2. Các quy luật chơi chính
- **4.2.1. Di chuyển:** Mỗi chướng ngại vật màu đỏ có vùng di chuyển tuần tra từ điểm khởi đầu (A) đến điểm kết thúc (B) với tốc độ nhanh – chậm khác nhau (`2.8` đến `5.0` đơn vị/giây). Người chơi dùng phím `W, A, S, D` / Phím mũi tên hoặc kéo Cần gạt cảm ứng trên điện thoại để điều khiển quả cầu lăn né tránh.
- **4.2.2. Thu thập vật phẩm và trang bị Khiên bảo vệ:** Thu thập 10 khối tinh thể màu vàng (+10 điểm/khối) và 2 viên Khiên bảo vệ màu xanh dương đặt ở hai bên đấu trường.
- **4.2.3. Tấn công và Phòng thủ:** Khi ăn Khiên bảo vệ, quả cầu kích hoạt lớp giáp trong **5.0 giây** (đổi sang màu xanh dương sáng), cho phép chủ động **lăn thẳng vào húc văng và phá hủy các chướng ngại vật màu đỏ** mà không bị mất mạng.
- **4.2.4. Điều kiện Thắng – Thua:**
  - **Chiến thắng:** Thu thập đủ 10/10 tinh thể năng lượng (100 điểm).
  - **Thất bại:** Hết cả 3 mạng do va chạm chướng ngại vật khi không có Khiên hoặc rơi khỏi sàn.

### 4.3. Phân tích và thiết kế các đối tượng tương tác trong môi trường ảo

| TT | Tên đối tượng | Hình khối 3D | Thành phần gắn kèm (Components) | Vai trò và Quy luật tương tác |
| :-: | :--- | :--- | :--- | :--- |
| 1 | **Player** | `Sphere` | `Rigidbody`, `SphereCollider`, `PlayerController.cs` | Nhận lực đẩy `AddForce`, lăn có quán tính và tương tác va chạm với mọi đối tượng. |
| 2 | **Ground & 4 Walls** | `Cube` | `BoxCollider`, `MeshRenderer` | Mặt sàn nâng đỡ quả cầu và 4 tường chắn giới hạn bản đồ. |
| 3 | **Crystal_Pickup** | `Cube` nghiêng 45° | `BoxCollider (Is Trigger)`, `Rotator.cs` | Tự xoay 3 trục; khi Player chạm vào sẽ ẩn đi và cộng +10 điểm. |
| 4 | **Shield_PowerUp** | `Sphere` | `SphereCollider (Is Trigger)`, `Rotator.cs` | Khi Player chạm vào sẽ kích hoạt Khiên bảo vệ trong 5 giây. |
| 5 | **Obstacle** | `Cube` | `BoxCollider`, `ObstaclePatrol.cs` | Tuần tra qua lại giữa A và B; trừ 1 mạng của Player hoặc bị phá hủy nếu Player đang có Khiên. |
| 6 | **Main Camera** | `Camera` | `Camera`, `CameraController.cs` | Bám theo Player từ trên cao với khoảng cách `offset` cố định trong `LateUpdate()`. |
| 7 | **GameCanvas** | `UI Canvas` | `GameManager.cs`, `VirtualJoystick.cs` | Hiển thị Điểm, Mạng, Trạng thái Khiên, Cần gạt cảm ứng và màn hình Thắng/Thua. |

### 4.4. Chi tiết mã nguồn C# triển khai các thành phần trong game

#### 1. Kịch bản điều khiển nhân vật và tương tác vật lý (`PlayerController.cs`)
```csharp
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 12f;
    public Vector3 spawnPoint = new Vector3(0f, 0.5f, 0f);
    public float shieldDuration = 5.0f;
    public bool isShieldActive = false;
    private float shieldTimer = 0f;

    public Color normalColor = new Color(0.0f, 0.85f, 0.75f);
    public Color shieldColor = new Color(0.15f, 0.55f, 1.0f);

    private Rigidbody rb;
    private Renderer playerRenderer;
    private float moveHorizontal;
    private float moveVertical;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        playerRenderer = GetComponent<Renderer>();
        spawnPoint = transform.position;
        ApplyPlayerColor(normalColor);
    }

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.isGameOver)
            return;

        ReadPlayerInput();

        if (isShieldActive)
        {
            shieldTimer -= Time.deltaTime;
            if (GameManager.Instance != null)
                GameManager.Instance.UpdateUI(true, Mathf.Max(0f, shieldTimer));

            if (shieldTimer <= 0f)
                DeactivateShield();
        }

        if (transform.position.y < -3.0f)
        {
            RespawnPlayer();
            if (GameManager.Instance != null)
                GameManager.Instance.LoseLife();
        }
    }

    void FixedUpdate()
    {
        if (GameManager.Instance != null && GameManager.Instance.isGameOver)
            return;

        Vector3 movement = new Vector3(moveHorizontal, 0.0f, moveVertical);
        rb.AddForce(movement * moveSpeed);
    }

    void OnTriggerEnter(Collider other)
    {
        Rotator item = other.GetComponent<Rotator>();
        if (item != null)
        {
            if (item.itemType == Rotator.ItemType.CrystalPickup)
            {
                other.gameObject.SetActive(false);
                if (GameManager.Instance != null)
                    GameManager.Instance.CollectPickup(10);
            }
            else if (item.itemType == Rotator.ItemType.ShieldPowerUp)
            {
                other.gameObject.SetActive(false);
                ActivateShield();
            }
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        ObstaclePatrol obstacle = collision.gameObject.GetComponent<ObstaclePatrol>();
        if (obstacle != null)
        {
            if (isShieldActive)
            {
                collision.gameObject.SetActive(false);
            }
            else
            {
                RespawnPlayer();
                if (GameManager.Instance != null)
                    GameManager.Instance.LoseLife();
            }
        }
    }

    private void ActivateShield()
    {
        isShieldActive = true;
        shieldTimer = shieldDuration;
        ApplyPlayerColor(shieldColor);
        if (GameManager.Instance != null)
            GameManager.Instance.UpdateUI(true, shieldTimer);
    }

    private void DeactivateShield()
    {
        isShieldActive = false;
        shieldTimer = 0f;
        ApplyPlayerColor(normalColor);
        if (GameManager.Instance != null)
            GameManager.Instance.UpdateUI(false, 0f);
    }

    private void RespawnPlayer()
    {
        transform.position = spawnPoint;
#if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = Vector3.zero;
#else
        rb.velocity = Vector3.zero;
#endif
        rb.angularVelocity = Vector3.zero;
    }

    private void ApplyPlayerColor(Color color)
    {
        if (playerRenderer != null && playerRenderer.material != null)
        {
            playerRenderer.material.color = color;
            if (playerRenderer.material.HasProperty("_BaseColor"))
                playerRenderer.material.SetColor("_BaseColor", color);
        }
    }

    private void ReadPlayerInput()
    {
        moveHorizontal = 0f;
        moveVertical = 0f;

        if (VirtualJoystick.Instance != null && VirtualJoystick.Instance.InputVector.sqrMagnitude > 0.001f)
        {
            moveHorizontal = VirtualJoystick.Instance.InputVector.x;
            moveVertical = VirtualJoystick.Instance.InputVector.y;
            return;
        }

#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) moveHorizontal -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) moveHorizontal += 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) moveVertical -= 1f;
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) moveVertical += 1f;
            return;
        }
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
        moveHorizontal = Input.GetAxis("Horizontal");
        moveVertical = Input.GetAxis("Vertical");
#endif
    }
}
```

#### 2. Kịch bản quản lý trò chơi và giao diện (`GameManager.cs`)
```csharp
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public int totalPickups = 10;
    public int currentPickups = 0;
    public int score = 0;
    public int lives = 3;
    public bool isGameOver = false;

    public Text scoreText;
    public Text livesText;
    public Text shieldText;
    public GameObject resultPanel;
    public Text resultTitleText;
    public Button restartButton;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        Time.timeScale = 1f;
        isGameOver = false;
        if (resultPanel != null) resultPanel.SetActive(false);
        if (restartButton != null)
        {
            restartButton.onClick.RemoveAllListeners();
            restartButton.onClick.AddListener(RestartGame);
        }
        UpdateUI(false, 0f);
    }

    public void CollectPickup(int points = 10)
    {
        if (isGameOver) return;
        score += points;
        currentPickups++;
        UpdateUI(false, 0f);
        if (currentPickups >= totalPickups) EndGame(true);
    }

    public void LoseLife()
    {
        if (isGameOver) return;
        lives--;
        UpdateUI(false, 0f);
        if (lives <= 0) EndGame(false);
    }

    public void UpdateUI(bool shieldActive, float shieldRemainingTime)
    {
        if (scoreText != null) scoreText.text = $"Điểm: {score} ({currentPickups}/{totalPickups})";
        if (livesText != null) livesText.text = $"Mạng: {Mathf.Max(0, lives)}";
        if (shieldText != null)
        {
            shieldText.text = shieldActive
                ? $"Khiên bảo vệ: ĐANG BẬT ({shieldRemainingTime:F1}s)"
                : "Khiên bảo vệ: Chưa kích hoạt";
        }
    }

    private void EndGame(bool isWin)
    {
        isGameOver = true;
        Time.timeScale = 0f;
        if (resultPanel != null) resultPanel.SetActive(true);
        if (resultTitleText != null)
        {
            resultTitleText.text = isWin
                ? $"CHIẾN THẮNG!\nTổng điểm: {score}"
                : $"THẤT BẠI (GAME OVER)\nĐiểm đạt được: {score}";
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
```

#### 3. Kịch bản Cần gạt cảm ứng cho Điện thoại (`VirtualJoystick.cs`)
```csharp
using UnityEngine;
using UnityEngine.EventSystems;

public class VirtualJoystick : MonoBehaviour, IDragHandler, IPointerUpHandler, IPointerDownHandler
{
    public static VirtualJoystick Instance { get; private set; }
    public RectTransform backgroundRect;
    public RectTransform handleRect;
    public float handleRange = 65f;
    public Vector2 InputVector { get; private set; } = Vector2.zero;

    void Awake()
    {
        Instance = this;
        if (backgroundRect == null)
            backgroundRect = GetComponent<RectTransform>();
    }

    public void OnPointerDown(PointerEventData eventData) { OnDrag(eventData); }

    public void OnDrag(PointerEventData eventData)
    {
        if (backgroundRect == null || handleRect == null) return;
        Vector2 localPoint;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            backgroundRect, eventData.position, eventData.pressEventCamera, out localPoint))
        {
            Vector2 radius = backgroundRect.sizeDelta * 0.5f;
            InputVector = new Vector2(localPoint.x / radius.x, localPoint.y / radius.y);
            if (InputVector.magnitude > 1.0f) InputVector = InputVector.normalized;
            handleRect.anchoredPosition = InputVector * handleRange;
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        InputVector = Vector2.zero;
        if (handleRect != null) handleRect.anchoredPosition = Vector2.zero;
    }
}
```

---

## Chương 5: KẾT LUẬN VÀ HƯỚNG PHÁT TRIỂN

### 5.1. Các kết quả đạt được
- **Về mặt lý thuyết và công nghệ:** Nắm vững kiến trúc Engine Unity, hệ thống vật lý 3D (`Rigidbody`, `Collider`, `AddForce`), phân biệt chính xác `OnCollisionEnter` và `OnTriggerEnter`, đồng thời xây dựng công cụ `RollABallSceneBuilder` tự động hóa dựng cảnh 3D bằng 1 cú nhấp chuột.
- **Ứng dụng game:** Hoàn thành trò chơi 3D **Roll-A-Ball** chạy trên cả Unity Editor và triển khai trực tuyến trên nền tảng Web/Mobile tại [https://rollball.onrender.com/](https://rollball.onrender.com/).

### 5.2. Hướng phát triển
- Bổ sung hiệu ứng hạt (`Particle System`) và âm thanh sống động khi thu thập tinh thể hoặc phá hủy chướng ngại vật.
- Hỗ trợ chế độ nhiều người chơi (Multiplayer) qua mạng Internet.
- Tăng thêm số lượng màn chơi (Level 2, Level 3) với địa hình dốc, cầu nhảy và bẫy lò xo.
- Cải thiện trí thông minh nhân tạo (`NavMeshAgent`) cho chướng ngại vật tự động đuổi theo người chơi.

---

## DANH MỤC TÀI LIỆU THAM KHẢO
1. Ryan Henson Creighton, *Unity 3D Game Development by Example*, Packt Publishing, 2010.
2. Will Goldstone, *Unity Game Development Essentials*, Packt Publishing, 2009.
3. Efraim Meulenberg, *Game Development with Unity*, VTC, 2010.
4. Efraim Meulenberg, *Game Development for iPhone/iPad Using Unity iPhone*, VTC, 2010.
5. Unity Technologies, *Unity 6 Documentation & Scripting API Reference*, [https://docs.unity3d.com/](https://docs.unity3d.com/).
6. Unity Learn, *Roll-a-Ball Official 3D Beginner Tutorial*, [https://learn.unity.com/project/roll-a-ball](https://learn.unity.com/project/roll-a-ball).

