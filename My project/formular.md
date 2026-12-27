# Công thức lực và chuyển động đang có

Tài liệu này tổng hợp các công thức đang được thực thi trong code Unity. Phần công thức Coulomb được dùng để mô phỏng lực; phần điện trường chỉ dùng để vẽ đường sức.

## 1. Lực Coulomb giữa hai hạt

**Nguồn:** `Assets/Scripts/View/Particle/ParticleSimulation.cs`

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

**Nguồn:** `Assets/Scripts/Model/Particle.cs`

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

**Nguồn:** `Assets/Scripts/View/ElectricFieldView.cs`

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

**Nguồn:** `Assets/Scripts/View/Particle/ParticleSimulation.cs`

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

## 6. Năng lượng tương đối electron–proton

**Nguồn:** `Assets/Scripts/View/Radiation.cs`

Code chỉ xét electron và proton gần nhất trong phạm vi 10 Å. Với vị trí tương đối $\mathbf r=\mathbf x_e-\mathbf x_p$, vận tốc tương đối $\mathbf v=\mathbf v_e-\mathbf v_p$ và khối lượng giảm:

$$
\mu=\frac{m_e m_p}{m_e+m_p}
$$

Động năng tương đối đổi sang eV:

$$
K_{rel}=\frac{1}{2}\mu\lVert\mathbf v\rVert^2 C_E,
\qquad C_E=103.64\;\frac{\text{eV}}{\text{u}\cdot(\text{Å/fs})^2}
$$

Thế năng Coulomb đã softening và năng lượng cơ học tương đối:

$$
U=-\frac{C_E K_C}{\sqrt{\lVert\mathbf r\rVert^2+\varepsilon^2}},
\qquad E=K_{rel}+U
$$

Trong đó $K_C=0.138935\;\text{u·Å}^3/(\text{fs}^2\text{·e}^2)$ và $\varepsilon=0.2\;\text{Å}$. Công thức trong module này giả định cặp electron–proton; nó không tổng quát hóa theo điện tích như lực Coulomb của `ParticleSimulation`.

## 7. Bắt electron và tạo hydrogen

**Nguồn:** `Assets/Scripts/View/Radiation.cs`

Code kiểm tra lúc cặp vừa qua điểm gần nhất bằng $\mathbf r\cdot\mathbf v\ge0$ và $\mathbf r\cdot\mathbf v-\lVert\mathbf v\rVert^2\Delta t<0$, đồng thời yêu cầu $\lVert\mathbf r\rVert<5\;\text{Å}$. Nếu $E\le0$, một lần bắt trạng thái liên kết được thử với xác suất `boundDecayChance` tại sự kiện này.

Nếu năng lượng trước khi tạo hydrogen là $E$, năng lượng phát xạ được ước tính:

$$
E_\gamma=E+E_R,\qquad E_R=13.6\;\text{eV}
$$

Chỉ phát photon khi $E_\gamma>0$; nếu không, phần năng lượng được cộng vào bộ đếm `quantumEv`, không phát photon. Trường hợp electron còn tự do ($E>0$), module dùng tiết diện bắt xấp xỉ cho mức $n=1$:

$$
\sigma=2.105\times10^{-6}\frac{E_R^2}{E(E_R+E)}\;\text{Å}^2,
\qquad
b=\frac{\lVert\mathbf r\times\mathbf v\rVert}{\sqrt{2E/(C_E\mu)}}
$$

Bắt xảy ra khi $\pi b^2<\texttt{captureBoost}\,\sigma$. `captureBoost` là hệ số tăng xác suất hiệu dụng để sự kiện dễ quan sát, nên kết quả không còn là tốc độ bắt vật lý tuyệt đối khi giá trị khác 1.

## 8. Bức xạ hãm (bremsstrahlung)

**Nguồn:** `Assets/Scripts/View/Radiation.cs`

Với electron tự do có $E>0.1\;\text{eV}$, gia tốc Coulomb electron dùng trong ước lượng bức xạ là:

$$
\mathbf a=\frac{K_C}{m_e(\lVert\mathbf r\rVert^2+\varepsilon^2)^{3/2}}\mathbf r
$$

Công suất và năng lượng photon trung bình dùng trong xác suất phát:

$$
P=\frac{2}{3}\frac{K_C\lVert\mathbf a\rVert^2}{c^3}C_E,
\qquad
\overline E_\gamma=\frac{E-E_{min}}{\ln(E/E_{min})},
\qquad E_{min}=0.1\;\text{eV}
$$

Mỗi bước thử phát photon với xác suất code tính là:

$$
p=\frac{P\Delta t\,\texttt{bremsBoost}}{\overline E_\gamma}
$$

Nếu phát, năng lượng photon được lấy theo phân bố log-uniform từ $E_{min}$ đến $E$:

$$
E_\gamma=E_{min}\left(\frac{E}{E_{min}}\right)^u,
\qquad u\sim\mathcal U(0,1)
$$

Code giảm vận tốc tương đối để trừ năng lượng photon khỏi động năng, rồi phát photon theo hướng ngẫu nhiên nằm trong mặt phẳng vuông góc với $\mathbf a$. `bremsBoost` cũng là hệ số tăng sự kiện; khi lớn hơn 1, xác suất mô phỏng không còn biểu diễn trực tiếp suất phát vật lý.

## 9. Quy ước hiển thị photon

**Nguồn:** `Assets/Scripts/View/PhotonSystem.cs`

Code suy ra bước sóng vật lý từ năng lượng photon bằng $hc=12398.42\;\text{eV·Å}$:

$$
\lambda=\frac{hc}{E_\gamma}\;\text{Å}
$$

Để gói sóng nhìn rõ trong scene, bước sóng dùng để vẽ được scale và giới hạn riêng:

$$
\lambda_{drawn}=\operatorname{clamp}(\lambda\cdot s,0.5,50)\;\text{Å},
\qquad s=\texttt{waveScale}
$$

Màu marker và sóng được chọn từ bước sóng vật lý đổi sang nm, không phải từ $\lambda_{drawn}$. Photon di chuyển với $c=2997.92458\;\text{Å/fs}$ theo thời gian mô phỏng. Gói sóng có chiều dài tối thiểu `packetLength` và được kéo dài tới ít nhất ba bước sóng vẽ; sau khi ra khỏi buồng, vệt giữ trong `trailTime` giây thực.
