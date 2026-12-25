# Công thức lực và chuyển động đang có

Tài liệu này tổng hợp các công thức đang được thực thi trong code Unity. Phần công thức Coulomb được dùng để mô phỏng lực; phần điện trường chỉ dùng để vẽ đường sức.

## 1. Lực Coulomb giữa hai hạt

**Nguồn:** `Assets/Scripts/View/ParticleSimulation.cs:33–40`

Với hai hạt $a$ và $b$, vector nối từ $b$ đến $a$ là:

$$
\mathbf{r}_{ab} = \mathbf{x}_a - \mathbf{x}_b
$$

Khoảng cách bình phương sau khi thêm softening:

$$
d_{ab}^{2} = \lVert \mathbf{r}_{ab} \rVert^{2} + \varepsilon^{2}
$$

Lực Coulomb tác dụng lên $a$ do $b$ theo quy ước vector trong code:

$$
\mathbf{F}_{a \leftarrow b} = K q_a q_b \frac{\mathbf{r}_{ab}}{\left(\lVert \mathbf{r}_{ab} \rVert^{2} + \varepsilon^{2}\right)^{3/2}}
$$

Theo định luật III Newton:

$$
\mathbf{F}_{b \leftarrow a} = -\mathbf{F}_{a \leftarrow b}
$$

Trong đó:

- `K = 0.138935 u·Å³/(fs²·e²)` — hằng số Coulomb trong hệ đơn vị của project.
- `ε = 0.2 Å` — `Softening`, làm mẫu số hữu hạn khi hai hạt ở sát nhau.
- `q_a`, `q_b` đo bằng `e`; vị trí đo bằng `Å`.
- Kết quả lực đo bằng `u·Å/fs²`.
- Tích điện tích dương tạo lực đẩy; tích âm tạo lực hút.
- Mỗi cặp chỉ được tính một lần (`j = i + 1`), sau đó cộng `F_ab` vào `a` và lực đối nhau vào `b`.

Tổng lực điện tác dụng lên hạt $i$ là tổng các lực cặp:

$$
\mathbf{F}_i = \sum_{j \ne i} \mathbf{F}_{i \leftarrow j}
$$

## 2. Gia tốc và cập nhật trạng thái hạt

**Nguồn:** `Assets/Scripts/Model/Particle.cs:26–33`

Gia tốc được suy ra từ định luật II Newton:

$$
\mathbf{a} = \frac{\mathbf{F}}{m}
$$

Trong `Step(dt)`, code cập nhật vận tốc trước rồi dùng vận tốc mới cập nhật vị trí:

$$
\mathbf{v}_{n+1} = \mathbf{v}_{n} + \frac{\mathbf{F}_{n}}{m}\,\Delta t
$$

$$
\mathbf{x}_{n+1} = \mathbf{x}_{n} + \mathbf{v}_{n+1}\,\Delta t
$$

Sau bước cập nhật, lực tích lũy được đặt lại:

$$
\mathbf{F} \leftarrow \mathbf{0}
$$

Đây là cách tích phân semi-implicit Euler (Euler–Cromer). `dt` đo bằng `fs`, khối lượng bằng `u`, vận tốc bằng `Å/fs`. Sau mỗi bước, lực tích lũy được đặt lại về vector 0 để bước sau tính lại.

## 3. Điện trường dùng để dựng đường sức

**Nguồn:** `Assets/Scripts/View/ElectricFieldView.cs:56–70`

Tại điểm $\mathbf{x}$, code cộng đóng góp hướng của từng điện tích:

$$
\mathbf{r}_i = \mathbf{x} - \mathbf{x}_i,
\qquad
d_i = \max\!\left(\lVert \mathbf{r}_i \rVert,\, 0.01\,\text{Å}\right)
$$

$$
\mathbf{E}_{\text{direction}}(\mathbf{x}) = \sum_i q_i\,\frac{\mathbf{r}_i}{d_i^{3}}
$$

Code bỏ hằng số Coulomb `k` vì chỉ cần hướng đường sức. Sau đó `field.normalized` xác định hướng bước; dấu của điện tích gốc quyết định hướng tiến hay lùi khi trace. Điện tích bằng 0 bị bỏ qua.

**Lưu ý:** Đây là trường vector phục vụ hiển thị, không phải phép tính lực độc lập trong mô phỏng. Trong code hiện tại không có bước áp dụng công thức `F = qE`; lực chuyển động được tính trực tiếp từ từng cặp hạt ở mục 1.

## 4. Va chạm với thành buồng

**Nguồn:** `Assets/Scripts/View/ParticleSimulation.cs:47–54`

Khi hạt vượt biên theo trục $k$, code kẹp vị trí về mặt thành và đảo thành phần vận tốc theo trục đó. Gọi $c_k$ là tọa độ tâm buồng và $h_k$ là nửa kích thước buồng:

$$
x_k \leftarrow c_k + \operatorname{sgn}(x_k-c_k)\,h_k
$$

$$
v_k \leftarrow -\operatorname{sgn}(x_k-c_k)\,|v_k|
$$

Đây là xử lý va chạm trực tiếp bằng cách đổi vận tốc, không phải lực đàn hồi được tính theo thời gian.

## 5. Công thức chưa được dùng làm lực

- `ParticleLauncher` gán vận tốc ban đầu theo hướng tia camera (`ray.direction * launchVelocity`); thao tác này không tạo thêm lực.
- `Particle.AddForce(f)` chỉ cộng lực vào biến `Force`; nguồn lực hiện được gọi trong `ParticleSimulation` khi tính Coulomb.
- Không thấy lực hấp dẫn, lực từ, lực cản hay lực tiếp xúc lò xo trong các script dưới `Assets` hiện tại.
