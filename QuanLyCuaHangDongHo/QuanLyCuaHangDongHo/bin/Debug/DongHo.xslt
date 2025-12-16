<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
	<xsl:output method="html" indent="yes"/>

	<xsl:template match="/">
		<html>
			<head>
				<title>Danh sách Đồng Hồ</title>
				<style>
					body { font-family: Arial, sans-serif; }
					h2 { color: #2E4053; text-align: center; }
					table { border-collapse: collapse; width: 100%; margin-top: 20px; }
					th, td { border: 1px solid #ddd; padding: 10px; text-align: left; }
					th { background-color: #4CAF50; color: white; }
					tr:nth-child(even) { background-color: #f2f2f2; }
					tr:hover { background-color: #ddd; }
					.price { text-align: right; font-weight: bold; color: #d32f2f; }
					.center { text-align: center; }
				</style>
			</head>
			<body>
				<h2>DANH SÁCH ĐỒNG HỒ CỬA HÀNG</h2>
				<table>
					<tr>
						<th>Mã ĐH</th>
						<th>Tên Đồng Hồ</th>
						<th>Đơn Vị</th>
						<th>Đơn Giá</th>
						<th>Tồn Kho</th>
						<th>Mã NCC</th>
					</tr>
					<xsl:for-each select="NewDataSet/DongHo">
						<tr>
							<td>
								<xsl:value-of select="MaDongHo"/>
							</td>
							<td>
								<xsl:value-of select="TenDongHo"/>
							</td>
							<td class="center">
								<xsl:value-of select="DonViTinh"/>
							</td>
							<td class="price">
								<xsl:value-of select="format-number(DonGia, '###,###')"/> VNĐ
							</td>
							<td class="center">
								<xsl:value-of select="SoLuong"/>
							</td>
							<td>
								<xsl:value-of select="MaNCC"/>
							</td>
						</tr>
					</xsl:for-each>
				</table>
			</body>
		</html>
	</xsl:template>
</xsl:stylesheet>