<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
	<xsl:output method="html" indent="yes"/>

	<xsl:template match="/">
		<html>
			<head>
				<title>Báo Cáo Hóa Đơn</title>
				<style>
					body { font-family: Segoe UI, Tahoma, Geneva, Verdana, sans-serif; }
					h2 { color: navy; text-align: center; }
					table { border-collapse: collapse; width: 80%; margin: auto; }
					th, td { border: 1px solid #999; padding: 10px; }
					th { background-color: #555; color: white; text-align: center; }
					.money { text-align: right; color: #c0392b; font-weight: bold; }
					.total-row { background-color: #eee; font-weight: bold; }
				</style>
			</head>
			<body>
				<h2>BÁO CÁO DOANH THU BÁN HÀNG</h2>
				<table>
					<thead>
						<tr>
							<th>Số Hóa Đơn</th>
							<th>Nhân Viên Lập</th>
							<th>Ngày Lập</th>
							<th>Tổng Tiền</th>
						</tr>
					</thead>
					<tbody>
						<xsl:for-each select="NewDataSet/HoaDon">
							<tr>
								<td style="text-align:center">
									<xsl:value-of select="SoHoaDon"/>
								</td>
								<td>
									<xsl:value-of select="MaNhanVien"/>
								</td>
								<td style="text-align:center">
									<xsl:value-of select="substring(NgayLap, 1, 10)"/>
								</td>
								<td class="money">
									<xsl:value-of select="format-number(TongTien, '###,###')"/> VNĐ
								</td>
							</tr>
						</xsl:for-each>
					</tbody>
				</table>
			</body>
		</html>
	</xsl:template>
</xsl:stylesheet>