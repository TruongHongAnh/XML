<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
	<xsl:output method="html" indent="yes"/>

	<xsl:template match="/">
		<html>
			<head>
				<title>Nhà Cung Cấp</title>
				<style>
					body { font-family: Arial, sans-serif; }
					h2 { color: #2E4053; text-align: center; }
					table { border-collapse: collapse; width: 100%; }
					th, td { border: 1px solid #ddd; padding: 8px; }
					th { background-color: #ff9800; color: white; }
				</style>
			</head>
			<body>
				<h2>DANH SÁCH NHÀ CUNG CẤP</h2>
				<table>
					<tr>
						<th>Mã NCC</th>
						<th>Tên Nhà Cung Cấp</th>
						<th>Địa Chỉ</th>
						<th>SĐT</th>
						<th>Email</th>
					</tr>
					<xsl:for-each select="NewDataSet/NhaCungCap">
						<tr>
							<td>
								<xsl:value-of select="MaNCC"/>
							</td>
							<td>
								<b>
									<xsl:value-of select="TenNCC"/>
								</b>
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