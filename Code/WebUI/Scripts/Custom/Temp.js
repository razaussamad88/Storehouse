"
        <div id="gridContainerUp" style="background-color:white; border: red 1px solid; display: block; min-height: 100px;">
                    <script type="text/javascript">
        (function($) {
            $.fn.swhgLoad = function(url, containerId, callback) {
                url = url + (url.indexOf('?') == -1 ? '?' : '&') + '__swhg=' + new Date().getTime();

                $('<div/>').load(url + ' ' + containerId, function(data, status, xhr) {
                    $(containerId).replaceWith($(this).html());
                    if (typeof(callback) === 'function') {
                        callback.apply(this, arguments);
                    }
                });
                return this;
            }

            $(function() {
                $('table[data-swhgajax="true"],span[data-swhgajax="true"]').each(function() {
                    var self = $(this);
                    var containerId = '#' + self.data('swhgcontainer');
                    var callback = getFunction(self.data('swhgcallback'));

                    $(containerId).parent().delegate(containerId + ' a[data-swhglnk="true"]', 'click', function() {
                        $(containerId).swhgLoad($(this).attr('href'), containerId, callback);
                        return false;
                    });
                })
            });

            function getFunction(code, argNames) {
                argNames = argNames || [];
                var fn = window, parts = (code || "").split(".");
                while (fn && parts.length) {
                    fn = fn[parts.shift()];
                }
                if (typeof (fn) === "function") {
                    return fn;
                }
                argNames.push(code);
                return Function.constructor.apply(null, argNames);
            }
        })(jQuery);
</script>
<table class="display" data-swhgajax="true" data-swhgcontainer="gridContainer" data-swhgcallback="GridUpdate">
<thead>
    <tr>
        <th scope="col">
PK ID            </th>
        <th scope="col">
Code            </th>
        <th scope="col">
Supplier Name            </th>
    </tr>
</thead>
<tfoot>
    <tr >
        <td colspan="3"><a data-swhglnk="true" href="/Home/GetSuppliers?page=1&amp;__swhg=1474153974325">1</a> 2 <a data-swhglnk="true" href="/Home/GetSuppliers?page=3&amp;__swhg=1474153974325">3</a> <a data-swhglnk="true" href="/Home/GetSuppliers?page=4&amp;__swhg=1474153974325">4</a> </td>
    </tr>
</tfoot>
<tbody>
    <tr>
        <td>1</td>
        <td>S-001</td>
        <td>Ali</td>
    </tr>
    <tr class="alt">
        <td>1</td>
        <td>S-001</td>
        <td>Ali</td>
    </tr>
</tbody>
</table>

    </div>

"