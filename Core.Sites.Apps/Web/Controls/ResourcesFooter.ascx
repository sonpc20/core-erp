<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ResourcesFooter.ascx.cs" Inherits="Core.Sites.Apps.Web.Controls.ResourcesFooter" %>
<script src="/Web/Resources/material/vendor/libs/jquery/jquery.js">                                        </script>
                                                                                                           
<script src="/Services/JsLabel.aspx?lang=<%= PortalContext.Language %>">                                   </script>
<script src='https://cdnjs.cloudflare.com/ajax/libs/bluebird/3.3.5/bluebird.min.js' type="text/javascript"></script>
<script src="/Web/Resources/es/dist/ej2.min.js" type="text/javascript">                                    </script>

<script src="/Web/Resources/Plugins/fancybox/fancybox.umd.js" type="text/javascript">                      </script>
<script src="/Web/Resources/Plugins/handsontable-6.2.2/handsontable.full.min.js" type="text/javascript">   </script>
<script>(function ($) { Fancybox.bind("[data-fancybox]", { Thumbs: { type: "classic", } }); })(jQuery);</script>

<script src="/Web/Resources/Scripts/Core.js" type="text/javascript"></script>
<script>
    ej.base.registerLicense('Ngo9BigBOggjHTQxAR8/V1NNaF5cXmBCf1FpRmJGdld5fUVHYVZUTXxaS00DNHVRdkdmWXpdcXRRRGRdWUN1WkZWYUA=');
    ej.base.enableRipple(window.ripple)
</script>

<script src="/Web/Resources/material/vendor/js/bootstrap.js">                               </script>
<script src="/Web/Resources/material/vendor/libs/popper/popper.js">                         </script>
<script src="/Web/Resources/material/vendor/libs/perfect-scrollbar/perfect-scrollbar.js">   </script>
<script src="/Web/Resources/material/vendor/libs/hammer/hammer.js">                         </script>
<script src="/Web/Resources/material/vendor/libs/node-waves/node-waves.js">                 </script>
<script src="/Web/Resources/material/vendor/libs/@algolia/autocomplete-js.js">              </script>
<script src="/Web/Resources/material/vendor/js/menu.js">                                    </script>
<script src="/Web/Resources/material/vendor/libs/swiper/swiper.js">                         </script>
                                                                                            
<script src="/Web/Resources/material/vendor/js/main.js">                                    </script>
                                                                                            
<script src="/Web/Resources/Scripts/linq/linq.min.js">                                      </script>
<script src="/Web/Resources/Scripts/jquery.pathchange.js">                                  </script>
<script src="/Web/Resources/Scripts/CoreAjax.js">                                           </script>
<script src="/Web/Resources/Scripts/Hub.js">                                                </script>
<script src="/Web/Resources/Scripts/NotificationCenter.js">                                 </script>
<script src="/Web/Resources/Scripts/UrlState.js">                                           </script>
<script src="/Web/Resources/Scripts/ModuleBase.js">                                         </script>
<script src="/Web/Resources/Scripts/ModuleGrid.js">                                         </script>
<script src="/Web/Resources/Scripts/ModuleGrid_FormEdit.js">                                </script>
<script src="/Web/Resources/Scripts/GridHot.js">                                            </script>
<script src="/Web/Resources/Scripts/GridHot.Inputs.js">                                     </script>
                                                                                            
<script src="/Web/Resources/Plugins/jquery.cookie/jquery.cookie.min.js">                    </script>
<script src="/Web/Resources/Plugins/signalR/jquery.signalR-2.3.0.min.js">                   </script>

<script src="/Web/Resources/Plugins/introjs/js.js"></script>

<script src="<%= AppSetting.HubServer %>/signalr/hubs"></script>
<script type="text/javascript">
    Core.verJs = '<%= JsAttribute.VerJs %>';
    Core.project = '<%= ConfigurationManager.AppSettings["Project"] %>';    
</script>

<script type="text/javascript">Core.receiverMessage(<%= ResponseMessage.Current.ToJson() %>);</script>