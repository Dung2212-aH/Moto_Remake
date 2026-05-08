# CatalogService Goals

File nay dung de theo doi cac muc tieu con lai de hoan thanh `CatalogService`.
Sau moi lan hoan thanh mot phan, xoa muc tieu tuong ung khoi file nay.

## API dang co logic service nhung chua expose endpoint

- Tao `BrandsController`
  - `GET /api/brands`

- Tao `VehicleModelsController`
  - `GET /api/vehicle-models`
  - Ho tro loc theo `maHangXe`
  - Ho tro `activeOnly`

- Tao `ProductsController`
  - `GET /api/products`
  - Ho tro filter/paging theo `ProductSearchDto`
  - `GET /api/products/{id}`
  - `GET /api/products/slug/{slug}`

- Sua response not found cho endpoint chi tiet category/product/brand/vehicle model
  - Tra `404 NotFound` khi entity khong ton tai
  - Khong tra `200 OK` voi body null

## Gateway

- Them route CatalogService vao `ApiGateway/ocelot.json`
  - Route `/api/categories`
  - Route `/api/brands`
  - Route `/api/vehicle-models`
  - Route `/api/products`
  - Route `/health` rieng cho CatalogService neu can phan biet service health

## Service/repository con thieu theo domain da co trong DbContext va DTO

- Hoan thien nghiep vu categories
  - Lay danh muc goc
  - Lay danh muc con theo `maDanhMucCha`
  - Lay danh muc theo slug
  - CRUD category cho admin
  - Validate slug trung

- Hoan thien nghiep vu brands
  - Lay brand theo id
  - Lay brand theo slug
  - CRUD brand cho admin
  - Validate ten hang/slug trung

- Hoan thien nghiep vu vehicle models
  - Lay dong xe theo id
  - Lay dong xe theo slug
  - CRUD dong xe cho admin
  - Validate ten dong xe trong cung hang/slug trung

- Hoan thien nghiep vu products
  - Tao san pham
  - Cap nhat san pham
  - Xoa mem/ngung hoat dong san pham
  - Validate category/brand/model/showroom ton tai
  - Validate slug trung
  - Validate ma san pham kinh doanh trung
  - Ho tro loc theo trang thai san pham
  - Ho tro sap xep san pham

- Hoan thien nghiep vu product variants
  - Lay bien the theo san pham
  - Lay bien the dang ban theo san pham
  - Lay bien the theo id
  - Lay bien the theo SKU
  - Tao bien the
  - Cap nhat bien the
  - Xoa/ngung ban bien the
  - Validate SKU trung

- Hoan thien nghiep vu product images
  - Lay anh theo san pham
  - Lay anh theo bien the
  - Lay anh chinh cua san pham
  - Them anh san pham
  - Cap nhat anh san pham
  - Xoa anh san pham
  - Dam bao moi san pham chi co mot anh chinh

- Hoan thien nghiep vu part compatibility
  - Repository cho `PartCompatibility`
  - Service lay phu tung tuong thich theo hang/dong xe/nam
  - Service lay xe tuong thich theo phu tung
  - CRUD cau hinh tuong thich cho admin

- Hoan thien nghiep vu showrooms
  - Repository cho `Showroom`
  - Lay danh sach showroom
  - Lay showroom theo id
  - Lay showroom theo slug
  - CRUD showroom cho admin

- Hoan thien nghiep vu posts
  - Repository cho `Post`
  - Lay danh sach bai viet da xuat ban
  - Lay bai viet theo id
  - Lay bai viet theo slug
  - Loc theo danh muc bai viet
  - CRUD bai viet cho admin

- Hoan thien nghiep vu FAQ
  - Repository cho `Faq`
  - Lay FAQ dang hoat dong
  - Loc FAQ theo danh muc
  - CRUD FAQ cho admin

- Hoan thien nghiep vu contact requests
  - Repository cho `ContactRequest`
  - Tao yeu cau lien he/tu van
  - Lay danh sach yeu cau cho admin
  - Cap nhat trang thai xu ly
  - Ghi nhan nguoi xu ly va thoi diem xu ly

- Hoan thien nghiep vu favorites
  - Repository cho `Favorite`
  - Lay danh sach yeu thich theo nguoi dung
  - Them san pham vao yeu thich
  - Xoa san pham khoi yeu thich
  - Kiem tra san pham da duoc yeu thich hay chua

- Hoan thien nghiep vu product reviews
  - Repository cho `ProductReview`
  - Lay danh gia theo san pham
  - Tao danh gia san pham
  - Cap nhat/xoa danh gia cua nguoi dung
  - Duyet/an danh gia cho admin
  - Tinh diem trung binh va tong so danh gia

## Bao mat va phan quyen

- Gan `[Authorize]` cho endpoint can dang nhap
  - Favorites
  - Reviews
  - Contact request neu can gan user

- Gan role admin cho endpoint quan tri
  - CRUD catalog
  - Duyet review
  - Xu ly contact request
  - Quan ly post/FAQ/showroom

- Thong nhat cach lay `MaNguoiDung` tu JWT claims

## Validation va loi API

- Chuan hoa response loi
  - `400 BadRequest` cho validation
  - `404 NotFound` khi khong tim thay
  - `409 Conflict` khi trung unique field

- Them validation nghiep vu
  - Gia khuyen mai khong lon hon gia goc
  - So luong ton khong am
  - Nam tuong thich hop le
  - Trang thai nam trong tap gia tri cho phep

## Data mapping va DTO

- Bo sung DTO can thiet cho update/admin
  - `BrandCreateDto`, `BrandUpdateDto`
  - `VehicleModelCreateDto`, `VehicleModelUpdateDto`
  - `ShowroomCreateDto`, `ShowroomUpdateDto`
  - `PostCreateDto`, `PostUpdateDto`
  - `FaqCreateDto`, `FaqUpdateDto`
  - `ProductImageUpdateDto`

- Kiem tra lai encoding comment tieng Viet bi loi mojibake trong mot so file

## Test va build

- Build `CatalogService` thanh cong

- Them test cho repository/service quan trong
  - Product search/filter/paging
  - Product detail mapping variants/images
  - Unique validation
  - Not found behavior

- Test smoke cac endpoint public
  - Categories
  - Brands
  - Vehicle models
  - Products list/detail

- Test route CatalogService qua ApiGateway

## Tai lieu API

- Cap nhat Swagger/OpenAPI cho CatalogService

- Ghi lai danh sach endpoint public/admin

- Ghi lai query parameters cho product search
