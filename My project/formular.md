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

Nguồn là Particle.cs và ParticleSimulation.cs. Gia tốc được tính theo định luật II Newton.

$$
\mathbf a=\frac{\mathbf F}{m}.
$$

Step trôi vị trí nửa bước, tính lực, cập nhật vận tốc rồi trôi thêm nửa bước.

$$
\mathbf x_{n+1/2}=\mathbf x_n+\frac12\mathbf v_n\Delta t,\quad
\mathbf v_{n+1}=\mathbf v_n+\frac{\mathbf F_{n+1/2}}{m}\Delta t,\quad
\mathbf x_{n+1}=\mathbf x_{n+1/2}+\frac12\mathbf v_{n+1}\Delta t.
$$

Lực tích lũy được đặt lại về 0 sau khi cập nhật vận tốc. Đơn vị gồm u, Å và fs.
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

## 10. Tích phân và lực liên kết hiện tại

Trong `ParticleSimulation.Step`, vị trí trôi nửa bước, lực được tính tại vị trí giữa bước, vận tốc nhận lực trong cả bước, rồi vị trí trôi nửa bước còn lại.

$$
x_{n+1/2}=x_n+\tfrac12 v_n\Delta t,\quad
v_{n+1}=v_n+F_{n+1/2}\Delta t/m,\quad
x_{n+1}=x_{n+1/2}+\tfrac12 v_{n+1}\Delta t.
$$

Đây là dạng drift–kick–drift. Mô phỏng dùng bước tối đa 0,0005 fs. Lực Coulomb bị bỏ qua giữa các nguyên tử thuộc cùng phân tử. Các thao tác phát xạ, giảm chấn và va thành có thể làm thay đổi năng lượng.

Thế Morse trong `MolecularForces` dùng khoảng cách cân bằng $r_0$, độ sâu $D_e$ và hệ số $\alpha=1.944\cdot0.741/r_0$ theo Å.

$$
V_M(r)=D_e\big[(1-e^{-\alpha(r-r_0)})^2-1\big].
$$

Với $\hat{r}$ hướng từ hạt b đến a, lực hướng tâm trên a là

$$
\mathbf F_a=-\frac{2\alpha D_e}{103.64}
e^{-\alpha(r-r_0)}\big(1-e^{-\alpha(r-r_0)}\big)\hat r.
$$

Hệ số 103,64 đổi từ eV sang đơn vị lực của mô phỏng. Code cắt liên kết khi $r>3r_0$. Các tham số theo cặp và bậc liên kết được tra trong bảng, với giá trị ước lượng cho cặp chưa có dữ liệu.

## 11. Góc và góc nhị diện

`BondAngles` dùng các vector đơn vị của miền liên kết và cặp electron riêng. Với $\mathbf u_i$ và trọng số $w_i$, lực tiếp tuyến được suy ra từ tổng đẩy gần đúng

$$
\mathbf P_i=\sum_{j\ne i}w_iw_j
\frac{\mathbf u_i-\mathbf u_j}{\max(|\mathbf u_i-\mathbf u_j|,0.2)^3}.
$$

Code chiếu $\mathbf P_i$ lên mặt phẳng vuông góc $\mathbf u_i$, nhân $9/(103.64r)$ và cộng lực đối vào tâm. Trọng số miền liên kết bằng 1, cặp riêng bằng 1,25. Đây là mô hình hình học gần đúng.

Với C=C có ba láng giềng ở mỗi C, mỗi bộ H–C=C–H đóng góp

$$
E_\mathrm{torsion}=\frac{V}{2}(1-\cos 2\varphi),\qquad
\frac{dE}{d\varphi}=V\sin(2\varphi).
$$

Code dùng $V=1$ eV mỗi bộ, tối đa bốn bộ cho C2H4. Góc được tính bằng tích có hướng và atan2. Lực được phân phối theo đạo hàm góc lên bốn nguyên tử và đổi sang đơn vị mô phỏng bằng 103,64. Bộ gần thẳng hàng được bỏ qua.

## 12. Ion và chuyển electron

Lõi đẩy ion độc lập trong `MolecularForces` dùng tổng bán kính hiệu dụng làm $r_0$, với giới hạn dưới 0,6 Å.

$$
\rho=\operatorname{clamp}(0.15r_0,0.15,0.5),\qquad
F_0=K|q_aq_b|\frac{r_0}{(r_0^2+\varepsilon^2)^{3/2}},
\qquad F_\mathrm{core}=F_0 e^{(r_0-r)/\rho}.
$$

Thế lõi tương ứng là $U_\mathrm{core}=\rho F_\mathrm{core}$. Bán kính lấy từ `AtomRadii` theo nguyên tố và điện tích. Bảng ion có phạm vi giới hạn, các trạng thái khác dùng ước lượng.

Trong nhánh Harpoon của `Radiation`, khoảng cách mềm $d=\sqrt{r^2+\varepsilon^2}$ và năng lượng ước lượng sau chuyển electron là

$$
\Delta E_\mathrm{released}=\frac{103.64K}{d}-(I-E_A)-E_\mathrm{bond}.
$$

$I$ là năng lượng ion hóa, $E_A$ là ái lực electron, $E_\mathrm{bond}$ là chi phí phá liên kết của chất nhận trong mô hình. Code xét kim loại có tối đa hai electron ngoài cùng và halogen có bảy electron ngoài cùng. Đây là quy tắc minh họa, chưa bao phủ mọi phản ứng.

Ion hóa do va chạm dùng động năng tương đối $E=\tfrac12\mu v_\mathrm{rel}^2\cdot103.64$ với $\mu=m_1m_2/(m_1+m_2)$. Nhánh nguyên tử xét ngưỡng ion hóa, khoảng cách tiếp cận và xác suất minh họa. Các phân tử đang liên kết được bỏ qua trong nhánh này.

## 13. Ổn định phân tử và thu buồng

`Molecule stability` giảm vận tốc nội bộ sau khi trừ chuyển động khối tâm và quay gần đúng.

$$
\mathbf v'_i=\mathbf V_\mathrm{cm}+\boldsymbol\omega\times\mathbf r_i+
e^{-\gamma\Delta t}\big[\mathbf v_i-\mathbf V_\mathrm{cm}-\boldsymbol\omega\times\mathbf r_i\big].
$$

$\gamma$ đo bằng 1/fs, mặc định 0,1. Năng lượng giảm được xem là truyền ra môi trường. Phép giảm chấn này có thể ảnh hưởng thời gian và khả năng phân ly.

Khi đổi kích thước buồng, `DragDrop` dùng $s=L_\mathrm{new}/L_\mathrm{old}$ để dịch khối tâm nhóm.

$$
\mathbf x'_i=\mathbf x_i+(\mathbf X_\mathrm{cm}-\mathbf C)(s-1).
$$

Sau đó nhóm được dịch thêm nếu vượt biên. Vận tốc được giữ nguyên. Nếu mật độ quá cao hoặc nhóm lớn hơn buồng, vẫn có thể xảy ra chồng lấn.

## 14. Dữ liệu phân tử và giới hạn mô hình

`molecule.json` cung cấp tọa độ ban đầu theo Å và bậc liên kết. Tạo phân tử từ danh sách không tính nghiệm hàm sóng phân tử. Chế độ AtomReal cho phân tử lấy mẫu orbital nguyên tử và vùng liên kết minh họa.

Bộ thử phản ứng trong `ParticleSimulation` quan sát cấu trúc sau một khoảng thời gian thực. MATCH biểu thị đạt điều kiện kiểm tra liên kết hoặc điện tích của trường hợp đó. OBSERVE biểu thị chưa đạt. Kết quả phụ thuộc tốc độ mô phỏng và điều kiện ban đầu.

## 15. Hướng thiết kế tiếp theo

Các nội dung sau là hướng nghiên cứu cho lần thiết kế tiếp theo.

- Xác định phạm vi mô phỏng và mức độ chính xác cần đạt cho từng hiện tượng.
- Phân biệt điện tích ion, điện tích riêng phần và số oxi hóa.
- Xem xét cơ chế thay đổi liên kết có xét năng lượng kích hoạt và bảo toàn năng lượng.
- Xác định cách biểu diễn ion đa nguyên tử, dung môi và mạng tinh thể.
- Đo sai lệch năng lượng, động lượng và cấu trúc trong các trường hợp tham chiếu.
