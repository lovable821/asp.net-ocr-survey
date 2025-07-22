<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Completed.aspx.cs" Inherits="Project_Survey.Completed" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />

    <link href="Content/Material/css/mdb.min.css" rel="stylesheet" />
    <link rel="stylesheet" href="https://fonts.googleapis.com/icon?family=Material+Icons" />
    <link rel="stylesheet" href="https://code.getmdl.io/1.3.0/material.indigo-pink.min.css" />

    <style>
        body {
            font-family: var(--mdb-font-roboto);
            line-height: 1.6;
           background: rgb(237,6,107);
background: radial-gradient(circle, rgba(237,6,107,1) 0%, rgba(30,94,170,1) 100%);
            color: #000000;
        }

        .radio label {
            padding-left: 10px;
        }

        .material-icons {
            vertical-align: bottom;
            margin-right: 10px;
        }

        .modal {
            display: none; /* Hidden by default */
            position: fixed; /* Stay in place */
            z-index: 1; /* Sit on top */
            padding-top: 100px; /* Location of the box */
            left: 0;
            top: 0;
            width: 100%; /* Full width */
            height: 100%; /* Full height */
            overflow: auto; /* Enable scroll if needed */
            background-color: rgb(0,0,0); /* Fallback color */
            background-color: rgba(0,0,0,0.4); /* Black w/ opacity */
        }

        /* Modal Content */
        .modal-content {
            background-color: #fefefe;
            margin: auto;
            padding: 20px;
            border: 1px solid #888;
            width: 400px;
        }

        /* The Close Button */
        .close {
            color: #aaaaaa;
            float: right;
            font-size: 28px;
            font-weight: bold;
        }

            .close:hover,
            .close:focus {
                color: #000;
                text-decoration: none;
                cursor: pointer;
            }
            .btn-ok{
                border:1px solid rgba(0,0,0,0.4);
                padding:6px;
                color:black !important;
                border-radius:4px;
                background-color:#ede7f6;
                text-decoration:none;
            }

            text{
        font-family:Helvetica, Arial, sans-serif;
        font-size:15px;
        pointer-events:none;
        font-weight:bold;
    }
    #chart{
        /*position:absolute;*/
        width:100%;
        height:500px;
        top:0;
       /* left:300px;*/
    }
    #question{
        /*position: absolute;*/
        width:400px;
        height:500px;
        top:0;
        /*left:820px;*/
    }
    #question h1{
        font-size: 30px;
        font-weight: bold;
        font-family: "Helvetica Neue", Helvetica, Arial, sans-serif;
        /*position: absolute;*/
        padding:10%;
    }
    .main-title{
        font-weight:bold;
        text-shadow:1px 1px #ddd;
    }
    </style>

</head>
<body>
    <form id="form1" runat="server">
        <div class="container mt-3">
            <div class="row">
                <div class="text-center col-md-12">
                    <h2 class="text-white main-title">Spin the wheel</h2>
                </div>
                 <div class="col-md-12">
                <asp:Panel runat="server" ID="pnlCoupon" Visible="true" HorizontalAlign="Center">
                    
                    <div class="row">
                        <div class="col-md-12">
                             <div id="chart"></div>
                        </div>
                         <%--<div class="col-md-6">
                              <div id="question" class="card bg-light"><h1></h1></div>
                        </div>--%>
                    </div>
                 
                   
    
    <script src="https://d3js.org/d3.v3.min.js" charset="utf-8"></script>

                    <div id="myModal" class="modal">
                        <div class="modal-content">
                            <h4>You Win
                                <label id="lblPrice"> <%=strAmt %> </label> , <br />Thank you for your participation, we will send the TnG e-pin soon upon verification.
                            </h4>
                            <a class="btn-ok" href="<%=redirecturl %>">Ok</a>

                        </div>

                    </div>



                </asp:Panel>
                <asp:Panel runat="server" ID="pnlMsg" Visible="false">
                    <div class="container" id="js-container1">
                        <h3>You Win</h3>
                        <h1><code>
                            <asp:Label ID="lblAmount" Text="" runat="server" /></code></h1>
                    </div>
                    <div class="demo-card-square mdl-card mdl-shadow--2dp w-100">
                        <div class="card-body p-5">
                            <h4>
                                <label>
                                    Thank you for your participation, we will send the TnG e-pin soon upon verification.
                                </label>
                            </h4>

                        </div>
                    </div>


                </asp:Panel>
                <asp:Panel runat="server" ID="pnlInvalid" Visible="false">
                    <div class="container" id="js-container2">
                        <h1><code>
                            <asp:Label ID="Label1" Text="" runat="server" /></code></h1>
                    </div>
                    <div class="demo-card-square mdl-card mdl-shadow--2dp w-100">
                        <div class="card-body p-5">
                            <h4>
                                <label>
                                    Invalid action
                                </label>
                            </h4>

                        </div>
                    </div>


                </asp:Panel>
               
                    <%--<h4>Completed : <asp:Label ID="lblOutlet" runat ="server" Text="" /></h4>--%>
                </div>

            </div>



        </div>
        <br />
        <br />
        <script>
            var flag = false;
            var padding = { top: 20, right: 40, bottom: 0, left: 0 },
                w = 350 - padding.left - padding.right,
                h = 350 - padding.top - padding.bottom,
                r = Math.min(w, h) / 2,
                rotation = 0,
                oldrotation = 0,
                picked = 100000,
                oldpick = [],
                color = d3.scale.category20();//category20c()
            //randomNumbers = getRandomNumbers();
            //http://osric.com/bingo-card-generator/?title=HTML+and+CSS+BINGO!&words=padding%2Cfont-family%2Ccolor%2Cfont-weight%2Cfont-size%2Cbackground-color%2Cnesting%2Cbottom%2Csans-serif%2Cperiod%2Cpound+sign%2C%EF%B9%A4body%EF%B9%A5%2C%EF%B9%A4ul%EF%B9%A5%2C%EF%B9%A4h1%EF%B9%A5%2Cmargin%2C%3C++%3E%2C{+}%2C%EF%B9%A4p%EF%B9%A5%2C%EF%B9%A4!DOCTYPE+html%EF%B9%A5%2C%EF%B9%A4head%EF%B9%A5%2Ccolon%2C%EF%B9%A4style%EF%B9%A5%2C.html%2CHTML%2CCSS%2CJavaScript%2Cborder&freespace=true&freespaceValue=Web+Design+Master&freespaceRandom=false&width=5&height=5&number=35#results
            var data =<%=priceAmount%>;
            var svg = d3.select('#chart')
                .append("svg")
                .data([data])
                .attr("width", w + padding.left + padding.right)
                .attr("height", h + padding.top + padding.bottom);
            var container = svg.append("g")
                .attr("class", "chartholder")
                .attr("transform", "translate(" + (w / 2 + padding.left) + "," + (h / 2 + padding.top) + ")");
            var vis = container
                .append("g");

            var pie = d3.layout.pie().sort(null).value(function (d) { return 1; });
            // declare an arc generator function
            var arc = d3.svg.arc().outerRadius(r);
            // select paths, use arc generator to draw
            var arcs = vis.selectAll("g.slice")
                .data(pie)
                .enter()
                .append("g")
                .attr("class", "slice");

            arcs.append("path")
                .attr("fill", function (d, i) { return color(i); })
                .attr("d", function (d) { return arc(d); });
            // add the text
            arcs.append("text").attr("transform", function (d) {
                d.innerRadius = 0;
                d.outerRadius = r;
                d.angle = (d.startAngle + d.endAngle) / 2;
                return "rotate(" + (d.angle * 180 / Math.PI - 90) + ")translate(" + (d.outerRadius - 10) + ")";
            })
                .attr("text-anchor", "end")
                .text(function (d, i) {
                    return data[i].label;
                });
            container.on("click", spin);
            function spin(d) {
                if (flag == false) {
                    flag = true;
                    container.on("click", null);
                    //all slices have been seen, all done
                    console.log("OldPick: " + oldpick.length, "Data length: " + data.length);
                    if (oldpick.length == data.length) {
                        console.log("done");
                        container.on("click", null);
                        return;
                    }
                    var ps = 360 / data.length,
                        pieslice = Math.round(1440 / data.length),
                        //rng = Math.floor((Math.random() * 1440) + 360);

                    //rng = Math.floor((0.5 * 1440) + 360);
                        //*** rng = Math.floor((0/13/4)*1440);



                     //(14 Option - Preset Position) / 14 Option / 4 (1440/360) * 1440
                     rng = Math.floor((14-<%=intPosition%>)/14/4*1440) + 360;



                    rotation = (Math.round(rng / ps) * ps);

                    console.log("ps: " + ps);
                    console.log("rng: " + rng);
                    console.log("rotation: " + rotation);

                    picked = Math.round(data.length - (rotation % 360) / ps);
                    //picked = 1;


                    picked = picked >= data.length ? (picked % data.length) : picked;
                    if (oldpick.indexOf(picked) !== -1) {
                        d3.select(this).call(spin);
                        return;
                    } else {
                        oldpick.push(picked);
                    }
                    rotation += 90 - Math.round(ps / 2);
                    vis.transition()
                        .duration(3000)
                        .attrTween("transform", rotTween)
                        .each("end", function () {
                            //mark question as seen
                            d3.select(".slice:nth-child(" + (picked + 1) + ") path");
                            //populate question
                            //  d3.select("#question h1")
                            //     .text(data[picked].question);
                            oldrotation = rotation;

                            /* Get the result value from object "data" */
                            console.log(data[picked].value)
                            window.setTimeout(function () {
                                newNum.text = data[picked].value;
                                //document.getElementById('lblPrice').innerHTML = data[picked].value;
                                var modal = document.getElementById("myModal");
                                
                                modal.style.display = "block";
                                //window.location.href = "Completed.aspx?cid=1131&amount=" + priceArray[num];
                                // var canvas = document.getElementById('canvas');
                                // canvas.style.display = 'none';
                            }, 1000);
                            /* Comment the below line for restrict spin to sngle time */
                            container.on("click", spin);
                        });



                } else {
                    return;
                }
            }
            //make arrow
            svg.append("g")
                .attr("transform", "translate(" + (w + padding.left + padding.right) + "," + ((h / 2) + padding.top) + ")")
                .append("path")
                .attr("d", "M-" + (r * .15) + ",0L0," + (r * .05) + "L0,-" + (r * .05) + "Z")
                .style({ "fill": "black" });
            //draw spin circle
            container.append("circle")
                .attr("cx", 0)
                .attr("cy", 0)
                .attr("r", 60)
                .style({ "fill": "white", "cursor": "pointer" });
            //spin text
            container.append("text")
                .attr("x", 0)
                .attr("y", 15)
                .attr("text-anchor", "middle")
                .text("SPIN")
                .style({ "font-weight": "bold", "font-size": "30px" });


            function rotTween(to) {
                var i = d3.interpolate(oldrotation % 360, rotation);
                return function (t) {
                    return "rotate(" + i(t) + ")";
                };
            }


            function getRandomNumbers() {
                var array = new Uint16Array(1000);
                var scale = d3.scale.linear().range([360, 1440]).domain([0, 100000]);
                if (window.hasOwnProperty("crypto") && typeof window.crypto.getRandomValues === "function") {
                    window.crypto.getRandomValues(array);
                    console.log("works");
                } else {
                    //no support for crypto, get crappy random numbers
                    for (var i = 0; i < 1000; i++) {
                        array[i] = Math.floor(Math.random() * 100000) + 1;
                    }
                }
                return array;
            }
        </script>

        <script src="Content/spinningwheel/script.js"></script>
        <script>
            var stage = new createjs.Stage("canvas");
            createjs.Ticker.timingMode = createjs.Ticker.RAF;
            createjs.Ticker.on("tick", tick);

            var c = new createjs.Container(),
                s = new createjs.Shape();

            var segments = 13,
                size = 150,
                angle = Math.PI * 2 / segments;
            var priceArray =<%=priceAmount%>;

            var colorArray =
                ['#d72323', '#ebe350', '#2c9f34', '#e17b16',
                '#534382',
                '#4ba3d3', '#d72323', '#ebe350', '#2c9f34',
                '#e17b16',
                '#d72323', '#ebe350', '#2c9f34'];

            var fontcolor =
                ['#fff', '#000', '#000', '#fff',
                '#000',
                 '#000', '#fff', '#fff', '#000',
                 '#fff',
                '#000', '#000', '#000'];
            // Draw a wheel  
            for (var i = 0, l = segments; i < l; i++) {
                s.graphics.f(colorArray[i])
                    .mt(0, 0)
                    .lt(Math.cos(angle * i) * size, Math.sin(angle * i) * size)
                    .arc(0, 0, size, i * angle, i * angle + angle)
                    .lt(0, 0);

                // Add text child
                var num = new createjs.Text(priceArray[i], (size / 12) + "px Arial Black", fontcolor[i])
                    .set({ textAlign: "center", regY: size - 5, rotation: angle * 180 / Math.PI * (i + 0.7) });
                c.addChild(num);
            }

            c.addChildAt(s, 0);
            c.x = c.y = size + 20;
            c.cache(-size, -size, size * 2, size * 2);


            c.rotation = -360 / segments / 2; // Rotate by 1/2 segment to align at 0

            // Red Notch
            var notch = new createjs.Shape();
            notch.x = c.x;
            notch.y = c.y - size;
            notch.graphics.f("red").drawPolyStar(0, 0, 12, 3, 2, 90);

            // Where the wheel should land
            var newNum = new createjs.Text("0", "0px Arial", "#000")
                .set({ x: c.x, y: c.y + size + 10, textAlign: "center" });


            stage.addChild(c, notch, newNum);

            // Mode. 0=stopped, 1=moving, 2=stopping
            c.mode = 0;
            // When clicked, cycle mode.
            c.on("click", function (e) {
                if (c.mode == 0) {
                    c.mode = 1;
                } else if (c.mode == 1) {
                    c.mode = 2;

                    // Slow down. Find the end angle, and tween to it
                    //var num = Math.random() * segments | 0, // Choose a number,
                    var num = <%=intPosition%>,
                        angleR = angle * 180 / Math.PI, // Angle in degrees
                        adjusted = (c.rotation - 360),	// Add to the current rotation
                        numRotations = Math.ceil(adjusted / 360) * 360 - num * angleR - angleR / 2; // Find the final number.

                    //newNum.text = priceArray[num]; // Show the end number
                    window.setTimeout(function () {
                        newNum.text = priceArray[num];
                        document.getElementById('lblPrice').innerHTML = priceArray[num];
                        var modal = document.getElementById("myModal");
                      //  modal.style.display = "block";

                        //window.location.href = "Completed.aspx?cid=1131&amount=" + priceArray[num];
                       // var canvas = document.getElementById('canvas');
                       // canvas.style.display = 'none';
                    }, 3000);
                    createjs.Tween.get(c)
                        .to({ rotation: numRotations }, 4000, createjs.Ease.cubicOut)
                        .call(function () { c.mode = 0; });
                }
            });


            function tick(event) {
                if (c.mode == 1) {
                    c.rotation -= 10; // Rotate if mode 1
                }
                stage.update(event);
            }
        </script>
    </form>

</body>
</html>
