<?xml version="1.0" encoding="utf-8"?>

<xsl:stylesheet version="1.0"
    xmlns:xsl="http://www.w3.org/1999/XSL/Transform">

  <xsl:template match="/">
    <html>
      <head>
				<style>
					body, html { font-family: Arial, Sans-serif; font-size: 12pt; }
				</style>
      </head>
      <body>
        <xsl:for-each select="Task">
					<p>
						Subject: <xsl:value-of select="Summary/@new"/><br/>
						Subject: SPO BTR Solutions<br/>
						CR Type: Client CR<br/>
						Due date: <xsl:value-of select="DueDate/@new"/><br/>
						Client: <xsl:value-of select="@taskListName"/><br/>
						Assigned to: Rick Hunsicker<br/>
						Priority: Normal<br/>
						Category: Invoice only (BTR Data Center)<br/>
						Estimate Required: No<br/>
						Description: <a href="{@taskUrl}" target="_blank"><xsl:value-of select="@taskUrl"/></a><br/>
						Status: <xsl:value-of select="Status/@new"/>
					</p>
        </xsl:for-each>
      </body>
    </html>
  </xsl:template>

</xsl:stylesheet>