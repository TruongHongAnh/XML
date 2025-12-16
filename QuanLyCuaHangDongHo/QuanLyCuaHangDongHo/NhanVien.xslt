<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
	<xsl:output method="html" indent="yes"/>

	<xsl:template match="/">
		<html>
			<head>
				<title>Danh sách Nhân Viên</title>
				<style>
					body { font-family: Arial, sans-serif; }
					h2 { color: #2E4053; text-align: center; }
					table { border-collapse: collapse; width: 100%; }
					th, td { border: 1px solid #ddd; padding: 8px; text-align: left; }
					th { background-color: #008CBA; color: white; }
					tr:nth-child(even) { background-color: #f2f2f2; }
				</style>
			</head>
			<body>
				<h2>DANH SÁCH NHÂN VIÊN</h2>
				<table>
					<tr>
						<th>Mã NV</th>
						<th>Họ Tên</th>
						<th>Ngày Sinh</th>
						<th>Địa Chỉ</th>
						<th>Số Điện Thoại</th>
						<th>Email</th>
					</tr>
					<xsl:for-each select="NewDataSet/NhanVien">
						<tr>
							<td>
								<b>
									<xsl:value-of select="MaNhanVien"/>
								</b>
							</td>
							<td>
								<xsl:value-of select="TenNhanVien"/>
							</td>
							<td>
								<xsl:value-of select="substring(NgaySinh, 1, 10)"/>
							</td>
							<td>
								<xsl:value-of select="DiaChi"/>
							</td>
							<td>
								<xsl:value-of select="SDT"/>
							</td>
							<td>
								<xsl:value-of select="Email"/>
							</td>
						</tr>
					</xsl:for-each>
				</table>
			</body>
		</html>
	</xsl:template>
</xsl:stylesheet>