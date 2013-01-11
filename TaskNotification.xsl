<?xml version="1.0" encoding="utf-8"?>

<xsl:stylesheet version="1.0"
    xmlns:xsl="http://www.w3.org/1999/XSL/Transform">

  <xsl:template match="/">
    <html>
      <head>
        <style>
					body, html { font-family: Arial, Sans-serif; font-size: 10pt; }
					table { border-collapse: collapse; }
					table.dataview1 { border: solid 1px #bbbbbb; }
					table.dataview1 th, table.dataview1 td { border: solid 1px #bbbbbb; font-size: 10pt; padding: 4px; vertical-align: top; }
					table.dataview1 td.changed { background: wheat; }
					table.dataview1 th { background-color: #dddddd; }
					table.dataview1 textarea { width: 100%; }
					table.noBorder td { border: none; padding: 0px; }
					.taskID { color: #7050C0; font-weight: bold; }
					.timestamp { color: Navy; }
					.changestamp { color: #777777; font-style: italic; }
					.ellipsis { color: #888888; }
					td.flags p { margin-top: 2px; margin-bottom: 2px; color: white; font-size: 6pt; }
				</style>
      </head>
      <body>
        <xsl:for-each select="Task">
          <p>[This is an automated email; responses are not monitored]</p>
          <p>
            Open:
            <a href="{@summaryUrl}">Summary</a>
            |
            <a href="{@taskListUrl}">
              <xsl:value-of select="@taskListName"/> task list
            </a>
            |
            <a href="{@taskUrl}">This task</a>
          </p>
          <p>
            <table border="0" cellpadding="0" cellspacing="0">
              <tr>
                <td>
                  <table class="dataView1">
                    <tr>
                      <th colspan="2">
                        Task Information
                      </th>
                    </tr>
                    <tr>
                      <td>Task list</td>
                      <td>
                        <xsl:value-of select="@taskListName"/>
                      </td>
                    </tr>
										<tr>
											<td>Task ID</td>
											<td class="taskID">
												<xsl:value-of select="@id"/>
											</td>
										</tr>
                    <tr>
                      <td>Summary</td>
                      <td>
                        <xsl:if test="Summary/@old != Summary/@new">
                          <xsl:attribute name="class">changed</xsl:attribute>
                        </xsl:if>
                        <xsl:value-of select="Summary/@new" disable-output-escaping="yes"/>
                      </td>
                    </tr>
                    <tr>
                      <td>Status</td>
                      <td>
                        <xsl:if test="not( Status/@old ) or Status/@old != Status/@new or @action = 'DELETED'">
                          <xsl:attribute name="class">changed</xsl:attribute>
                        </xsl:if>
                        <xsl:choose>
                          <xsl:when test="@action = 'NEW'">New</xsl:when>
                          <xsl:when test="@action = 'DELETED'">Deleted</xsl:when>
                          <xsl:otherwise>
                            <xsl:value-of select="Status/@new"/>
                          </xsl:otherwise>
                        </xsl:choose>
                      </td>
                    </tr>
                    <xsl:if test="DueDate/@new">
                      <tr>
                        <td>Due Date</td>
                        <td>
                          <xsl:if test="DueDate/@old != DueDate/@new">
                            <xsl:attribute name="class">changed</xsl:attribute>
                          </xsl:if>
                          <xsl:value-of select="DueDate/@new"/>
                        </td>
                      </tr>
                    </xsl:if>
                    <xsl:if test="Owner/@new">
                      <tr>
                        <td>Owner</td>
                        <td>
                          <xsl:if test="Owner/@old != Owner/@new">
                            <xsl:attribute name="class">changed</xsl:attribute>
                          </xsl:if>
                          <xsl:value-of select="Owner/@new"/>
                        </td>
                      </tr>
                    </xsl:if>
                    <xsl:if test="UserGroup">
                      <tr>
                        <td>Assigned Groups</td>
                        <td>
                          <xsl:for-each select="UserGroup">
                            <xsl:value-of select="@name"/>
                            <xsl:if test="position()!=last()">
                              <xsl:text>, </xsl:text>
                            </xsl:if>
                          </xsl:for-each>
                        </td>
                      </tr>
                    </xsl:if>
                    <xsl:if test="Assigned/@new">
                      <tr>
                        <td>Assigned</td>
                        <td>
                          <xsl:if test="Assigned/@old != Assigned/@new">
                            <xsl:attribute name="class">changed</xsl:attribute>
                          </xsl:if>
                          <xsl:value-of select="Assigned/@new"/>
                        </td>
                      </tr>
                    </xsl:if>
                    <xsl:if test="Category/@new">
                      <tr>
                        <td>Category</td>
                        <td>
                          <xsl:if test="Category/@old != Category/@new">
                            <xsl:attribute name="class">changed</xsl:attribute>
                          </xsl:if>
                          <xsl:value-of select="Category/@new"/>
                        </td>
                      </tr>
                    </xsl:if>
                    <xsl:if test="Priority/@new">
                      <tr>
                        <td>Priority</td>
                        <td>
                          <xsl:if test="Priority/@old != Priority/@new">
                            <xsl:attribute name="class">changed</xsl:attribute>
                          </xsl:if>
                          <xsl:value-of select="Priority/@new"/>
                        </td>
                      </tr>
                    </xsl:if>
                    <xsl:if test="Attachment">
                      <tr>
                        <td>Attachments</td>
                        <td>
                          <table class="noBorder">
                            <xsl:for-each select="Attachment">
                              <tr>
                                <td nowrap="nowrap">
                                  <a href="{@url}">
                                    <xsl:value-of select="@name"/>
                                  </a>&#160;<xsl:value-of select="@size"/>
                                </td>
                              </tr>
                            </xsl:for-each>
                          </table>
                        </td>
                      </tr>
                    </xsl:if>
                    <xsl:if test="Body/@old != Body/@new">
                      <tr>
                        <td colspan="2" class="changed">Task detail changed</td>
                      </tr>
                    </xsl:if>
                    <tr>
                      <td colspan="2" class="changed">
                        Modified by
                        <xsl:value-of select="@user"/>
                      </td>
                    </tr>
                    <xsl:if test="Error">
                      <tr>
                        <td colspan="2">An error occurred generating this email.  View source for details.</td>
                      </tr>
                    </xsl:if>
                  </table>
                </td>
                <td width="8"/>
                <td class="flags">
                  <xsl:if test="Error">
                    <div style="display:none;">
                      ERROR: <xsl:value-of select="Error"/>
                    </div>
                  </xsl:if>
                  <p>
                    <b>Rule Flags</b>
                  </p>
                  <p>
                    Task List [<xsl:value-of select="@taskListName"/>]
                  </p>
                  <p>
                    Status [<xsl:choose>
                      <xsl:when test="@action = 'NEW'">New</xsl:when>
                      <xsl:when test="@action = 'DELETED'">Deleted</xsl:when>
                      <xsl:otherwise>
                        <xsl:value-of select="Status/@new"/>
                      </xsl:otherwise>
                    </xsl:choose>]
                  </p>
                  <p>
                    Owner [<xsl:value-of select="Owner/@new"/>]
                  </p>
                  <p>
                    Assigned Groups [<xsl:for-each select="UserGroup">
                      <xsl:value-of select="@name"/>
                      <xsl:if test="position()!=last()">
                        <xsl:text>,</xsl:text>
                      </xsl:if>
                    </xsl:for-each>]
                  </p>
                  <p>
                    Assigned [<xsl:value-of select="Assigned/@new"/>]
                  </p>
                  <p>
                    Priority [<xsl:value-of select="Priority/@new"/>]
                  </p>
                  <xsl:if test="Summary/@old != Summary/@new">
                    <p>Trigger [Summary]</p>
                  </xsl:if>
                  <xsl:if test="Body/@old != Body/@new">
                    <p>Trigger [Body]</p>
                  </xsl:if>
                  <xsl:if test="Status/@old != Status/@new">
                    <p>Trigger [Status]</p>
                  </xsl:if>
                  <xsl:if test="DueDate/@old != DueDate/@new">
                    <p>Trigger [DueDate]</p>
                  </xsl:if>
                  <xsl:if test="Owner/@old != Owner/@new">
                    <p>Trigger [Owner]</p>
                  </xsl:if>
                  <xsl:if test="Assigned/@old != Assigned/@new">
                    <p>Trigger [Assigned]</p>
                  </xsl:if>
                  <xsl:if test="Category/@old != Category/@new">
                    <p>Trigger [Category]</p>
                  </xsl:if>
                  <xsl:if test="Priority/@old != Priority/@new">
                    <p>Trigger [Priority]</p>
                  </xsl:if>
                </td>
              </tr>
            </table>
          </p>
          <xsl:if test="@excludeBody = 'False'">
            <detail/>
          </xsl:if>
        </xsl:for-each>
      </body>
    </html>
  </xsl:template>

</xsl:stylesheet>