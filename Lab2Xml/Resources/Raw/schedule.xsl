<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
	<xsl:output method="html" encoding="utf-8" indent="yes"/>

	<xsl:template match="/schedule">
		<html lang="uk">
			<head>
				<meta charset="utf-8"/>
				<title>Розклад</title>
				<style>
					body { font-family: Arial, sans-serif; margin: 24px; }
					h1 { font-size: 22px; }
					.meta { color: #555; margin-bottom: 12px; }
					table { border-collapse: collapse; width: 100%; }
					th, td { border: 1px solid #999; padding: 6px 8px; text-align: left; vertical-align: top; }
					th { background: #e8eef7; }
					tr:nth-child(even) td { background: #f7f7f7; }
				</style>
			</head>
			<body>
				<h1>Розклад занять</h1>
				<div class="meta">
					Знайдено записів: <xsl:value-of select="count(lesson)"/>.
					Спосіб аналізу: <xsl:value-of select="@method"/>.
					Сформовано: <xsl:value-of select="@generated"/>.
				</div>
				<table>
					<tr>
						<th>№</th>
						<th>День</th>
						<th>Пара</th>
						<th>Предмет</th>
						<th>Тип</th>
						<th>Годин</th>
						<th>Викладач</th>
						<th>Додатково</th>
					</tr>
					<xsl:for-each select="lesson">
						<tr>
							<td>
								<xsl:value-of select="@id"/>
							</td>
							<td>
								<xsl:value-of select="@day"/>
							</td>
							<td>
								<xsl:value-of select="@pair"/>
							</td>
							<td>
								<xsl:value-of select="@subject"/>
							</td>
							<td>
								<xsl:value-of select="@type"/>
							</td>
							<td>
								<xsl:value-of select="@hours"/>
							</td>
							<td>
								<xsl:value-of select="@teacher"/>
							</td>
							<td>
								<xsl:if test="@dates">
									<xsl:value-of select="@dates"/>;
								</xsl:if>
								<xsl:for-each select="*">
									<xsl:value-of select="local-name()"/>: <xsl:value-of select="."/>
									<xsl:if test="position() != last()">; </xsl:if>
								</xsl:for-each>
							</td>
						</tr>
					</xsl:for-each>
				</table>
			</body>
		</html>
	</xsl:template>
</xsl:stylesheet>